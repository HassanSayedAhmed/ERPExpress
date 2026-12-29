using System.Data.Common;
using System.Text.Json;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Erp.Configuration.Changes;

/// <summary>
/// The one way to change a setting (C-12): preview, then save with a reason, now or on a date. Values, lists, locks, contract
/// profiles and restores all use it. The save checks everything again inside its transaction.
/// </summary>
public sealed partial class ChangeService(
    IServiceScopeFactory scopes, CallContext call, IPermissions permissions, ICompanyDirectory companies, SituationReader reader, SettingsCache cache,
    IEnumerable<ISettingRule> rules, IDataProtectionProvider protection, IRecordIdMaker ids, IClock clock, ILogger<ChangeService> log)
{
    public const string Permission = "settings.change";

    private const int ShortestReason = 3;
    private const int LongestReason = 1000;

    /// <summary>module-manifest §2. It is a promise between modules and not a business number.</summary>
    private static readonly TimeSpan AnswerTime = TimeSpan.FromSeconds(2);

    private readonly ChangeTokens _tokens = new(protection);
    private readonly ItemPlanner _planner = new(reader, ids);
    private readonly IReadOnlyCollection<ISettingRule> _rules = [.. rules];

    public async Task<ChangePreview> PreviewAsync(ChangeInput input, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        await NeedPersonAsync(input.TenantId, ct);
        input = input with { EffectiveFrom = input.EffectiveFrom is { } from ? Times.Stored(from) : null };
        var now = await reader.ReadAsync(input.TenantId, ct);
        var plan = await PlanAsync(input, now, Start(input), ids.Next(), ct);
        var impact = await AskAsync(plan, ct);
        return new ChangePreview
        {
            PreviewToken = _tokens.Make(new PreviewedChange(
                input, call.SignedIn.UserId, call.Company.TenantId, ItemPlanner.Fingerprint(input, now, await _planner.OfRecordsAsync(input, ct)))),
            Companies = plan.Effect.Reached.Count, OrdersInProgress = impact.OrdersInProgress, Users = impact.Users,
            Stops = [.. impact.Stops.Select(s => new StoppedNow(s.Kind, s.Name, s.Count))],
            Differences = [.. plan.Items.Select(i => i.Item)], BrokenRules = plan.Effect.BrokenRules,
        };
    }

    public async Task<SavedChange> SaveAsync(string previewToken, string reason, CancellationToken ct = default)
    {
        var why = Checked(reason);
        var seen = _tokens.Read(previewToken);
        // A token belongs to the person who saw the effect, in the company where they saw it.
        if (seen.ActorId != call.SignedIn.UserId || seen.ActorCompany != call.Company.TenantId)
        {
            throw new DomainException(ErrorCode.NotValid);
        }

        var input = seen.Input;
        var actor = await NeedPersonAsync(input.TenantId, ct);
        // The modules are asked before the lock, because they may take a while. The rules are checked again inside it.
        var impact = await AskAsync(await PlanAsync(input, await ReadAsync(seen, ct), Start(input), ids.Next(), ct), ct);
        SavedChange? saved = null;
        await InStoreAsync(input.TenantId, why, async (store, inside) =>
        {
            var now = await ReadAsync(seen, inside);
            var start = Start(input);
            var id = ids.Next();
            var plan = await PlanAsync(input, now, start, id, inside);
            if (plan.Effect.BrokenRules is [var broken, ..])
            {
                throw Broken(broken);
            }

            var effect = SettingJson.Write(new { companies = plan.Effect.Reached.Count, ordersInProgress = impact.OrdersInProgress, users = impact.Users });
            var state = input.EffectiveFrom is null ? ChangeState.Applied : ChangeState.Scheduled;
            await store.AddAsync(new NewChange(id, call.SignedIn.UserId, actor, why, start, state, effect.GetRawText(), plan.Items), inside);
            saved = new SavedChange(id, state, start);
        }, ct);
        return saved!;
    }

    /// <param name="changeId">The change.</param>
    /// <param name="tenantId">The company that it is about. Null for a change of the platform or of a market.</param>
    /// <param name="reason">Why it is cancelled.</param>
    /// <param name="ct">To stop.</param>
    public async Task<SavedChange> CancelAsync(RecordId changeId, int? tenantId, string reason, CancellationToken ct = default)
    {
        var why = Checked(reason);
        await NeedPersonAsync(tenantId, ct);
        SavedChange? saved = null;
        await InStoreAsync(tenantId, why, async (store, inside) =>
        {
            var change = await store.FindAsync(changeId, inside) ?? throw new DomainException(ErrorCode.NotFound);
            var now = Times.Stored(clock.UtcNow);
            if (change.State != ChangeState.Scheduled || change.EffectiveFrom <= now)
            {
                throw new DomainException(SettingErrors.AlreadyStarted);
            }

            var items = SettingJson.Read<ChangedItem[]>(JsonElement.Parse(change.Items));
            var before = await reader.ReadAsync(tenantId, inside);
            // A setting can leave the product after it was planned. Nobody owns it then, and only the platform admin cancels it.
            foreach (var item in items)
            {
                NeedOwner(before.Platform.Definitions.GetValueOrDefault(item.Key)?.ChangeableBy ?? SettingOwner.Admin);
            }

            var after = new Situation(
                before.Platform.With(before.Platform.Values.Without(changeId), before.Platform.ItemStates.Without(changeId)),
                [.. before.Companies.Select(c => c with { Own = c.Own.With(c.Own.Values.Without(changeId), c.Own.ItemStates.Without(changeId)) })]);
            var keys = items.Select(i => i.Key).Where(before.Platform.Definitions.ContainsKey).ToHashSet();
            if (EffectFinder.Find(before, after, keys, change.EffectiveFrom, _rules).BrokenRules is [var broken, ..])
            {
                throw Broken(broken);
            }

            await store.CancelAsync(change, now, inside);
            saved = new SavedChange(changeId, change.State, change.EffectiveFrom);
        }, ct);
        return saved!;
    }

    private sealed record Plan(IReadOnlyList<PlannedItem> Items, Effect Effect, IReadOnlyCollection<(string Module, string Key)> Keys);

    private async Task<Plan> PlanAsync(ChangeInput input, Situation before, DateTime at, RecordId changeId, CancellationToken ct)
    {
        if (input.Items.Count == 0)
        {
            throw new DomainException(ErrorCode.NotValid);
        }

        foreach (var item in input.Items)
        {
            NeedOwner((before.Platform.Definitions.GetValueOrDefault(item.Key) ?? throw new DomainException(ErrorCode.NotFound, item.Key)).ChangeableBy);
        }

        var items = await _planner.PlanAsync(input, before, at, changeId, ct);
        before = InReach(input, before);
        var values = items.Where(i => i.Value is not null && i.Record is null).Select(i => (i.Slot, i.Value!)).ToList();
        var states = items.Where(i => i.State is not null).Select(i => (i.Slot, i.State!)).ToList();
        var after = input.TenantId is null
            ? before with { Platform = before.Platform.With(before.Platform.Values.With(values), before.Platform.ItemStates.With(states)) }
            : before with { Companies = [.. before.Companies.Select(c => c with { Own = c.Own.With(c.Own.Values.With(values), c.Own.ItemStates.With(states)) })] };
        var keys = items.Select(i => i.Item.Key).ToHashSet();
        var effect = EffectFinder.Find(before, after, keys, at, _rules);
        if (input.TenantId is { } tenant && items.Any(i => i.Record is not null) && effect.Reached.Count == 0)
        {
            // The value of a product does not change the company's own, and still the change is about this company.
            effect = effect with { Reached = [tenant] };
        }

        return new Plan(items, effect, [.. keys.Select(k => (before.Platform.Define(k).Module, k))]);
    }

    /// <summary>Only the companies under the places that change, and each market also without a company, so that a rule holds there too.</summary>
    private static Situation InReach(ChangeInput input, Situation all)
    {
        if (input.TenantId is not null)
        {
            return all;
        }

        var isAll = input.Items.Any(i => i.Level == SettingLevel.Platform);
        var markets = isAll
            ? all.Platform.Markets.Concat(all.Companies.Select(c => c.Facts.MarketCode!)).Distinct().ToList()
            : [.. input.Items.Select(i => i.ScopeId!).Distinct()];
        return all with
        {
            Companies =
            [
                .. all.Companies.Where(c => isAll || markets.Contains(c.Facts.MarketCode!)),
                .. markets.Select(m => new CompanyNow(new CompanyFacts(null, m), CompanySettings.Empty)),
                .. isAll ? [new CompanyNow(CompanyFacts.Platform, CompanySettings.Empty)] : Array.Empty<CompanyNow>(),
            ],
        };
    }

    /// <summary>The stores now, or a refusal if somebody changed one of the settings after the preview.</summary>
    private async Task<Situation> ReadAsync(PreviewedChange seen, CancellationToken ct)
    {
        var now = await reader.ReadAsync(seen.Input.TenantId, ct);
        if (ItemPlanner.Fingerprint(seen.Input, now, await _planner.OfRecordsAsync(seen.Input, ct)) == seen.Fingerprint)
        {
            return now;
        }

        var last = await reader.LastEditAsync(
            seen.Input.TenantId, [.. seen.Input.Items.Select(i => i.Key)], [.. seen.Input.Items.Select(i => i.OptionId).OfType<RecordId>()], ct);
        throw new DomainException(SettingErrors.StalePreview) { ChangedByUserId = last?.By?.Value, ChangedAt = last?.At };
    }

    /// <summary>
    /// Runs in the transaction of one store, after the number of the settings is raised. A change of a company also keeps the
    /// platform's settings still, through a connection of its own: it reads there and writes nothing (T-04).
    /// </summary>
    private async Task InStoreAsync(int? tenantId, string reason, Func<IChangeStore, CancellationToken, Task> work, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        await EnterAsync(scope.ServiceProvider.GetRequiredService<CallContext>(), tenantId, reason, ct);
        IChangeStore store = tenantId is null ? scope.ServiceProvider.GetRequiredService<PlatformChangeStore>() : scope.ServiceProvider.GetRequiredService<CompanyChangeStore>();
        Task ChangeAsync(CancellationToken token) => store.InTransactionAsync(
            async inside =>
            {
                await store.RaiseVersionAsync(inside);
                await work(store, inside);
            },
            token);
        if (tenantId is null)
        {
            await ChangeAsync(ct);
        }
        else
        {
            await using var above = scopes.CreateAsyncScope();
            var platform = above.ServiceProvider.GetRequiredService<PlatformChangeStore>();
            await platform.InTransactionAsync(
                async inside =>
                {
                    await platform.HoldAsync(inside);
                    await ChangeAsync(inside);
                },
                ct);
        }

        await cache.ReadAgainAsync(tenantId, CancellationToken.None);
    }

    private async Task EnterAsync(CallContext inside, int? tenantId, string reason, CancellationToken ct)
    {
        inside.SetPerson(call.SignedIn);
        (inside.Ip, inside.RequestId, inside.Reason) = (call.Ip, call.RequestId, reason);
        if (tenantId is not { } tenant || tenant == call.Company.TenantId)
        {
            inside.Enter(call.Company, call.ActorKind, call.GrantId);
        }
        else
        {
            // The log of the company says that it was somebody of the platform.
            inside.Enter((await FindAsync(tenant, ct)).Place, ActorKind.Support);
        }
    }

    private async Task<CompanyRecord> FindAsync(int tenantId, CancellationToken ct) =>
        (await companies.FindManyAsync([tenantId], ct)).SingleOrDefault() ?? throw new DomainException(ErrorCode.NotFound);

    /// <summary>Who may change settings here at all. <see cref="NeedOwner"/> asks for each setting.</summary>
    private async Task<ChangeActor> NeedPersonAsync(int? tenantId, CancellationToken ct)
    {
        _ = call.SignedIn;
        if (call.ReadOnly)
        {
            throw new DomainException(ErrorCode.NotAllowed);
        }

        await permissions.NeedAsync(Permission, ct);
        if (IsAdmin)
        {
            if (tenantId is { } tenant)
            {
                await FindAsync(tenant, ct);
            }

            return ChangeActor.Admin;
        }

        if (tenantId is null)
        {
            throw new DomainException(SettingErrors.NotAllowedToChange);
        }

        if (tenantId != call.Company.TenantId)
        {
            throw new DomainException(ErrorCode.NotFound);
        }

        return call.ActorKind switch
        {
            ActorKind.User => ChangeActor.Account,
            ActorKind.Implementer => ChangeActor.Implementer,
            _ => throw new DomainException(SettingErrors.NotAllowedToChange),
        };
    }

    private bool IsAdmin => call is { ActorKind: ActorKind.User, Company.IsPlatform: true };

    private void NeedOwner(SettingOwner owner)
    {
        var may = IsAdmin || owner == SettingOwner.AdminAccount || (owner == SettingOwner.AdminImplementer && call.ActorKind == ActorKind.Implementer);
        if (!may)
        {
            throw new DomainException(SettingErrors.NotAllowedToChange);
        }
    }

    private DateTime Start(ChangeInput input)
    {
        var now = Times.Stored(clock.UtcNow);
        return input.EffectiveFrom is not { } from ? now
            : from > now ? from
            : throw new DomainException(ErrorCode.NotValid)
            {
                FieldTexts = new Dictionary<string, Text2> { ["effectiveFrom"] = new("الميعاد ده عدّى. اختار ميعاد جاي", "This time has passed. Choose a later one") },
            };
    }

    /// <summary>
    /// Asks each module that owns one of the settings. A late or a broken module stops here: "no answer" is never "no effect".
    /// </summary>
    private async Task<Impact> AskAsync(Plan plan, CancellationToken ct)
    {
        if (plan.Effect.Reached.Count == 0)
        {
            return Impact.None;
        }

        var answers = await Task.WhenAll(plan.Keys.GroupBy(k => k.Module).Select(g => AskAsync(g.Key, new ImpactQuestion([.. g.Select(k => k.Key)], plan.Effect.Reached), ct)));
        // One person can work with two modules, so the numbers of people are not added.
        return new Impact(answers.Sum(a => a.OrdersInProgress), answers.Max(a => a.Users), [.. answers.SelectMany(a => a.Stops)]);
    }

    private async Task<Impact> AskAsync(string module, ImpactQuestion question, CancellationToken ct)
    {
        using var late = CancellationTokenSource.CreateLinkedTokenSource(ct);
        late.CancelAfter(AnswerTime);
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var answers = scope.ServiceProvider.GetServices<IModuleAnswers>().Single(a => a.Module == module);
            return await answers.ImpactAsync(question, late.Token).WaitAsync(late.Token);
        }
        catch (Exception e) when (!ct.IsCancellationRequested && e is OperationCanceledException or InvalidOperationException or DbException or TimeoutException)
        {
            LogNoAnswer(log, e, module);
            throw new DomainException(SettingErrors.EffectNotReady);
        }
    }

    private static string Checked(string reason)
    {
        var why = reason?.Trim() ?? "";
        return why.Length < ShortestReason ? throw new DomainException(ErrorCode.ReasonNeeded)
            : why.Length > LongestReason ? throw new DomainException(ErrorCode.NotValid)
            : why;
    }

    private static DomainException Broken(BrokenNow rule) => new(rule.Refusal, rule.Rule)
    {
        FieldTexts = new Dictionary<string, Text2> { ["message"] = rule.Message, ["howToFix"] = rule.HowToFix },
    };

    [LoggerMessage(LogLevel.Error, "The module {Module} did not say what a change of its settings does, so the change was refused")]
    private static partial void LogNoAnswer(ILogger log, Exception e, string module);
}
