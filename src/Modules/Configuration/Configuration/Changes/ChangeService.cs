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
                input, call.SignedIn.UserId, call.Company.TenantId, ItemPlanner.Fingerprint(input, now, await _planner.OfRecordsAsync(input, ct)), Print(plan.Outside))),
            Companies = plan.Effect.Reached.Count, OrdersInProgress = impact.OrdersInProgress, Users = impact.Users,
            Stops = [.. impact.Stops.Select(s => new StoppedNow(s.Kind, s.Name, s.Count))],
            Differences = [.. plan.Items.Select(i => i.Item)], BrokenRules = plan.Effect.BrokenRules, After = plan.After, OutOfRange = await NamedAsync(plan.Outside, ct),
        };
    }

    /// <param name="previewToken">From the preview that the person saw.</param>
    /// <param name="reason">Why.</param>
    /// <param name="outOfRange">What happens to the companies that a new range leaves outside. Needed when the preview named some.</param>
    /// <param name="ct">To stop.</param>
    public async Task<SavedChange> SaveAsync(string previewToken, string reason, OutOfRangeChoice? outOfRange = null, CancellationToken ct = default)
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
        var impact = await AskAsync(await PlanAsync(input, await ReadAsync(seen, ct), Start(input), ids.Next(), ct, outOfRange), ct);
        SavedChange? saved = null;
        var touched = new List<int>();
        await InStoreAsync(input.TenantId, why, touched, async (store, inside) =>
        {
            var now = await ReadAsync(seen, inside);
            var start = Start(input);
            var id = ids.Next();
            var plan = await PlanAsync(input, now, start, id, inside, outOfRange);
            if (Print(plan.Outside) != seen.Outside)
            {
                throw await StaleAsync(input, now, inside);
            }

            if (plan.Outside.Count > 0 && outOfRange is null)
            {
                throw new DomainException(SettingErrors.ValueOutOfRange, plan.Outside[0].Slot.Name);
            }

            if (plan.Effect.BrokenRules is [var broken, ..])
            {
                throw Broken(broken);
            }

            var effect = SettingJson.Write(new { companies = plan.Effect.Reached.Count, ordersInProgress = impact.OrdersInProgress, users = impact.Users });
            var state = input.EffectiveFrom is null ? ChangeState.Applied : ChangeState.Scheduled;
            var change = new NewChange(id, call.SignedIn.UserId, actor, why, start, state, effect.GetRawText(), plan.Items);
            if (plan.Fixes.Count > 0)
            {
                change = change with { BatchId = ids.Next(), BatchCompanies = [.. plan.Fixes.Select(f => f.TenantId)] };
                // The companies first. Each store has a transaction of its own (T-04), and a stop in the middle must not leave
                // a range with values outside it. A company that was done already fits, so the admin only saves again.
                foreach (var (tenant, fixId, items) in plan.Fixes)
                {
                    await InCompanyAsync(tenant, why, (own, token) => own.AddAsync(change with { Id = fixId, Items = items, BatchCompanies = [] }, token), inside);
                    touched.Add(tenant);
                }
            }

            await store.AddAsync(change, inside);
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
        var touched = new List<int>();
        await InStoreAsync(tenantId, why, touched, async (store, inside) =>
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

            if (KeepsALock(before.Platform.Values, changeId) || before.Companies.Any(c => KeepsALock(c.Own.Values, changeId)))
            {
                throw new DomainException(SettingErrors.PlannedChangeFirst);
            }

            // What the change did to companies goes with it.
            var fixes = tenantId is null && change.BatchId is { } batch ? await OfBatchAsync(batch, inside) : [];
            IReadOnlySet<RecordId> gone = fixes.Values.Append(changeId).ToHashSet();
            var after = new Situation(
                tenantId is null
                    ? before.Platform.With(before.Platform.Values.Without(gone), before.Platform.ItemStates.Without(gone), before.Platform.Policies.Without(gone))
                    : before.Platform,
                [.. before.Companies.Select(c => c with { Own = c.Own.With(c.Own.Values.Without(gone), c.Own.ItemStates.Without(gone)) })]);
            var keys = items.Select(i => i.Key).Where(before.Platform.Definitions.ContainsKey).ToHashSet();
            if (EffectFinder.Find(before, after, keys, change.EffectiveFrom, _rules).BrokenRules is [var broken, ..])
            {
                throw Broken(broken);
            }

            NeedInRange(before, after, keys, change.EffectiveFrom);
            if (RangeFinder.OfCompanies(before, after, keys, change.EffectiveFrom) is [var outside, ..])
            {
                throw ItemPlanner.Refuse(SettingErrors.ValueOutOfRange, before.Platform.Define(outside.Slot.Name), outside.Fault.Message);
            }

            foreach (var (tenant, fixId) in fixes)
            {
                await InCompanyAsync(tenant, why, async (own, token) => await own.CancelAsync((await own.FindAsync(fixId, token))!, now, token), inside);
                touched.Add(tenant);
            }

            await store.CancelAsync(change, now, inside);
            saved = new SavedChange(changeId, change.State, change.EffectiveFrom);
        }, ct);
        return saved!;
    }

    private sealed record Plan(IReadOnlyList<PlannedItem> Items, Effect Effect, IReadOnlyCollection<(string Module, string Key)> Keys)
    {
        public required IReadOnlyList<ValueAfter> After { get; init; }

        /// <summary>Values of companies that the new range does not allow.</summary>
        public required IReadOnlyList<Outside> Outside { get; init; }

        /// <summary>What the change does to them, once the admin has chosen.</summary>
        public required IReadOnlyList<CompanyFix> Fixes { get; init; }
    }

    private sealed record CompanyFix(int TenantId, RecordId ChangeId, IReadOnlyList<PlannedItem> Items);

    private async Task<Plan> PlanAsync(ChangeInput input, Situation before, DateTime at, RecordId changeId, CancellationToken ct, OutOfRangeChoice? choice = null)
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
            ? before with
            {
                Platform = before.Platform.With(
                    before.Platform.Values.With(values), before.Platform.ItemStates.With(states),
                    before.Platform.Policies.With(items.Where(i => i.Policy is not null).Select(i => (i.Slot, i.Policy!)))),
            }
            : before with { Companies = [.. before.Companies.Select(c => c with { Own = c.Own.With(c.Own.Values.With(values), c.Own.ItemStates.With(states)) })] };
        var keys = items.Select(i => i.Item.Key).ToHashSet();
        var results = After(items, after, at);
        NeedInRange(before, after, keys, at);
        var outside = RangeFinder.OfCompanies(before, after, keys, at);
        if (outside.FirstOrDefault(o => input.TenantId is not null || o.IsPlanned) is { } wrong)
        {
            // A company has its own value to correct. A planned value of a company would start outside, so somebody looks at it first.
            throw ItemPlanner.Refuse(input.TenantId is null ? SettingErrors.PlannedChangeFirst : SettingErrors.ValueOutOfRange, before.Platform.Define(wrong.Slot.Name), wrong.Fault.Message);
        }

        var fixes = choice is { } chosen ? Fixes(outside, after, at, chosen) : [];
        if (fixes.Count > 0)
        {
            // The rules look at what the companies get, too.
            var rows = fixes.ToDictionary(f => f.TenantId, f => f.Items.Select(i => (i.Slot, i.Value!)));
            after = after with
            {
                Companies = [.. after.Companies.Select(c => rows.GetValueOrDefault(c.Facts.TenantId ?? 0) is { } more ? c with { Own = c.Own.With(c.Own.Values.With(more), c.Own.ItemStates) } : c)],
            };
        }

        var effect = EffectFinder.Find(before, after, keys, at, _rules);
        if (input.TenantId is { } tenant && items.Any(i => i.Record is not null) && effect.Reached.Count == 0)
        {
            // The value of a product does not change the company's own, and still the change is about this company.
            effect = effect with { Reached = [tenant] };
        }

        return new Plan(items, effect, [.. keys.Select(k => (before.Platform.Define(k).Module, k))]) { After = results, Outside = outside, Fixes = fixes };
    }

    /// <summary>The value in force at each place when the change starts, without the choice about companies outside a range.</summary>
    private static List<ValueAfter> After(IReadOnlyList<PlannedItem> items, Situation after, DateTime at)
    {
        var results = new List<ValueAfter>();
        foreach (var item in items.Where(i => i.Item.OptionId is null))
        {
            var own = item.Facts.TenantId is null ? CompanySettings.Empty : after.Companies.Single(c => c.Facts.TenantId == item.Facts.TenantId).Own;
            var found = new Resolver(after.Platform, own, item.Facts).Find(item.Item.Key, item.Place, at, item.Value is null ? [] : [item.Value]);
            results.Add(new ValueAfter(item.Item.Key, item.Item.Level, item.Item.ScopeId, found.Value, found.Source));
        }

        return results;
    }

    private IReadOnlyList<CompanyFix> Fixes(IReadOnlyList<Outside> outside, Situation after, DateTime at, OutOfRangeChoice choice) =>
    [
        .. outside.GroupBy(o => o.TenantId).Select(company =>
        {
            var changeId = ids.Next();
            var facts = after.Companies.Single(c => c.Facts.TenantId == company.Key).Facts;
            return new CompanyFix(company.Key, changeId,
            [
                .. company.Select(o =>
                {
                    var keeps = choice == OutOfRangeChoice.KeepAsException;
                    // Without a near value the place goes back to the inherited one. A lock cannot stay without a value, so it takes that value.
                    var value = keeps ? o.Row.Value : o.Nearest
                        ?? (o.Row.IsLocked ? new Resolver(after.Platform, CompanySettings.Empty, facts).Find(o.Slot.Name, SettingPlace.Platform, at).Value : null);
                    var item = new ChangedItem(
                        value is null ? ChangeOp.Inherit : ChangeOp.SetValue, o.Slot.Name, o.Slot.Level, o.Slot.ScopeId, null, null, o.Row.Value, o.Slot.Level, value);
                    return new PlannedItem(item, null, new TimedValue(ids.Next(), value, o.Row.IsLocked, at, changeId) { IsRangeException = keeps }, null);
                }),
            ]);
        }),
    ];

    /// <summary>The values above the companies fit the range, or the change that makes it narrower brings new ones with it.</summary>
    private static void NeedInRange(Situation before, Situation after, IReadOnlySet<string> keys, DateTime from)
    {
        if (RangeFinder.Above(before, after, keys, from) is { } wrong)
        {
            throw ItemPlanner.Refuse(SettingErrors.ValueOutOfRange, before.Platform.Define(wrong.Key), wrong.Fault.Message);
        }
    }

    /// <summary>
    /// True when a planned row that starts after this change carries a lock, or the end of one, that this change brings. Without
    /// this change, that row would still do it.
    /// </summary>
    private static bool KeepsALock(TimedTable<TimedValue> values, RecordId changeId) => values.All.Where(v => v.Row.ChangeId == changeId)
        .Any(v => (values.InForce(v.Slot, v.Row.From.AddTicks(-1))?.IsLocked ?? false) != v.Row.IsLocked && values.After(v.Slot, v.Row.From).Any());

    private static string Print(IReadOnlyList<Outside> outside) => string.Join(',', outside.Select(o => o.Row.Id).Order());

    private async Task<IReadOnlyList<OutOfRangeNow>> NamedAsync(IReadOnlyList<Outside> outside, CancellationToken ct)
    {
        var names = outside.Count == 0 ? [] : (await companies.FindManyAsync([.. outside.Select(o => o.TenantId).Distinct()], ct)).ToDictionary(c => c.Place.TenantId, c => c.Name);
        return [.. outside.Select(o => new OutOfRangeNow(o.TenantId, names[o.TenantId], o.Slot.Name, o.Slot.Level, o.Slot.ScopeId, o.Row.Value!.Value, o.Nearest))];
    }

    /// <summary>The change that a batch made in each company and that has not been cancelled there.</summary>
    private async Task<Dictionary<int, RecordId>> OfBatchAsync(RecordId batch, CancellationToken ct)
    {
        var found = new Dictionary<int, RecordId>();
        await using var above = scopes.CreateAsyncScope();
        foreach (var tenant in await above.ServiceProvider.GetRequiredService<PlatformChangeStore>().CompaniesOfAsync(batch, ct))
        {
            await using var scope = scopes.CreateAsyncScope();
            await EnterAsync(scope.ServiceProvider.GetRequiredService<CallContext>(), tenant, "", ct);
            if (await scope.ServiceProvider.GetRequiredService<CompanyChangeStore>().FindInBatchAsync(batch, ct) is { } change)
            {
                found.Add(tenant, change);
            }
        }

        return found;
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

        throw await StaleAsync(seen.Input, now, ct);
    }

    private async Task<DomainException> StaleAsync(ChangeInput input, Situation now, CancellationToken ct)
    {
        var last = await reader.LastEditAsync(
            input.TenantId, [.. input.Items.Select(i => i.Key)], [.. input.Items.Select(i => i.OptionId).OfType<RecordId>()], ItemPlanner.Markets(input, now), ct);
        return new DomainException(SettingErrors.StalePreview) { ChangedByUserId = last?.By?.Value, ChangedAt = last?.At };
    }

    /// <summary>
    /// Runs in the transaction of one store, after the number of the settings is raised. A change of a company also keeps the
    /// platform's settings still, through a connection of its own: it reads there and writes nothing (T-04).
    /// </summary>
    /// <param name="tenantId">The company. Null for the platform and for a market.</param>
    /// <param name="reason">For the log.</param>
    /// <param name="touched">The companies that a change of the platform wrote to as well.</param>
    /// <param name="work">What to do.</param>
    /// <param name="ct">To stop.</param>
    private async Task InStoreAsync(int? tenantId, string reason, List<int> touched, Func<IChangeStore, CancellationToken, Task> work, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        await EnterAsync(scope.ServiceProvider.GetRequiredService<CallContext>(), null, reason, ct);
        var platform = scope.ServiceProvider.GetRequiredService<PlatformChangeStore>();
        try
        {
            await platform.InTransactionAsync(
                async inside =>
                {
                    if (tenantId is { } tenant)
                    {
                        await platform.HoldAsync(inside);
                        await InCompanyAsync(tenant, reason, (own, token) => work(own, token), inside);
                    }
                    else
                    {
                        await platform.RaiseVersionAsync(inside);
                        await work(platform, inside);
                    }
                },
                ct);
        }
        finally
        {
            // Also after a stop: a company that is done is done.
            foreach (var tenant in touched)
            {
                await cache.ReadAgainAsync(tenant, CancellationToken.None);
            }
        }

        await cache.ReadAgainAsync(tenantId, CancellationToken.None);
    }

    private async Task InCompanyAsync(int tenantId, string reason, Func<CompanyChangeStore, CancellationToken, Task> work, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        await EnterAsync(scope.ServiceProvider.GetRequiredService<CallContext>(), tenantId, reason, ct);
        var store = scope.ServiceProvider.GetRequiredService<CompanyChangeStore>();
        await store.InTransactionAsync(
            async inside =>
            {
                await store.RaiseVersionAsync(inside);
                await work(store, inside);
            },
            ct);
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
