using System.Globalization;
using System.Text.Json;
using Erp.Configuration.Catalogue.Lists;
using Erp.Configuration.Changes;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.Resolution;

/// <summary>The place that the admin looks at: the platform, one market, or one company with maybe a legal entity or a branch of it.</summary>
public sealed record AskedPlace(SettingLevel Level, string? MarketCode = null, int? TenantId = null)
{
    public static readonly AskedPlace Platform = new(SettingLevel.Platform);

    public RecordId? LegalEntityId { get; init; }

    public RecordId? BranchId { get; init; }

    public static AskedPlace Market(string code) => new(SettingLevel.Market, code);

    public static AskedPlace Company(int tenantId) => new(SettingLevel.Company, null, tenantId);

    public SettingPlace ToPlace() => TenantId is { } tenant ? SettingPlace.Of(tenant) with { LegalEntityId = LegalEntityId, BranchId = BranchId } : SettingPlace.Platform;
}

/// <param name="Id">The change.</param>
/// <param name="At">When it was saved.</param>
/// <param name="By">The name of the person. Null for a release or a job.</param>
/// <param name="Reason">Why.</param>
public sealed record SetBy(RecordId Id, DateTime At, string? By, string Reason);

public sealed record PlannedExplained(JsonElement? Value, DateTime From, SetBy? SetBy);

/// <param name="Level">The level.</param>
/// <param name="ScopeId">Which market, set, company or branch.</param>
/// <param name="ScopeName">Its name, if this module knows it. A market without a row has only its code.</param>
/// <param name="Value">Null when the level has no value of its own.</param>
/// <param name="IsLocked">The levels under it only read.</param>
/// <param name="IsRangeException">The admin kept it outside a newer range.</param>
/// <param name="InForce">This is the value that counts.</param>
/// <param name="SetBy">Who set it, when and why.</param>
/// <param name="Planned">What starts later here.</param>
public sealed record LevelExplained(
    SettingLevel Level, string? ScopeId, Text2? ScopeName, JsonElement? Value, bool IsLocked, bool IsRangeException, bool InForce, SetBy? SetBy,
    IReadOnlyList<PlannedExplained> Planned);

/// <summary>One change of this setting at one of the places that are shown.</summary>
/// <param name="State">By the time, and not by the row: a planned change whose day has come is an applied one.</param>
public sealed record HistoryLine(
    ChangeOp Op, SettingLevel Level, string? ScopeId, Text2? ScopeName, JsonElement? Old, JsonElement? New, DateTime EffectiveFrom, ChangeState State, SetBy SetBy);

public sealed record ValueExplained(Definition Definition, JsonElement Value, SettingLevel Source, SettingLevel? LockedBy)
{
    /// <summary>For the person who asks, at the place that is asked about.</summary>
    public required bool CanChange { get; init; }

    /// <summary>When the value in force changes next, as far as it is planned.</summary>
    public DateTime? NextChange { get; init; }

    /// <summary>What is allowed here now.</summary>
    public required ValueRange Range { get; init; }

    /// <summary>What this place itself says about the range. Null when it only follows the ones above it.</summary>
    public ValueRange? OwnRange { get; init; }

    /// <summary>For the dates of the screen. Null for the platform and for a market without a row.</summary>
    public string? TimeZone { get; init; }

    public required IReadOnlyList<LevelExplained> Levels { get; init; }

    /// <summary>The latest first.</summary>
    public required IReadOnlyList<HistoryLine> History { get; init; }

    /// <summary>The items, when the setting is a list.</summary>
    public required IReadOnlyList<Option> Options { get; init; }
}

/// <summary>
/// The answer to «ليه القيمة كده؟» (FR-022, FR-023): the value of every level here, who set it, when and why, what is planned,
/// and the last changes. It reads the stores and not the memory, so an admin never sees a value that another server just changed.
/// </summary>
public sealed class ExplainValue(IServiceScopeFactory scopes, ICompanyDirectory companies, IPermissions permissions, IPersonNames names, CallContext call, IClock clock)
{
    /// <summary>The drawer shows three, and the rest under «كل التغييرات» until the settings log comes (T235).</summary>
    private const int HistoryLength = 10;

    public async Task<ValueExplained> FindAsync(string key, AskedPlace asked, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(asked);
        await using var above = scopes.CreateAsyncScope();
        var store = above.ServiceProvider.GetRequiredService<PlatformSettingsContext>();
        var platform = await above.ServiceProvider.GetRequiredService<PlatformSettingsReader>().ReadAsync(ct, withVersion: false);
        var definition = platform.Definitions.GetValueOrDefault(key) ?? throw new DomainException(ErrorCode.NotFound);
        await using var inside = scopes.CreateAsyncScope();
        var company = asked.TenantId is { } tenant
            ? (await companies.FindManyAsync([tenant], ct)).SingleOrDefault() ?? throw new DomainException(ErrorCode.NotFound)
            : null;
        var own = CompanySettings.Empty;
        if (company is not null)
        {
            inside.ServiceProvider.GetRequiredService<CallContext>().Enter(company.Place);
            own = await inside.ServiceProvider.GetRequiredService<CompanySettingsReader>().ReadAsync(ct, withVersion: false);
        }

        var market = company?.MarketCode ?? await NeedMarketAsync(platform, asked, ct);
        var facts = new CompanyFacts(company?.Place.TenantId, market);
        var now = clock.UtcNow;
        var place = asked.ToPlace();
        var resolver = new Resolver(platform, own, facts);
        var found = resolver.Explain(key, place, now);

        // Each level with its change, and the last changes at the same places.
        var scopesHere = found.Levels.Where(l => l.Level is SettingLevel.Platform or SettingLevel.Market or >= SettingLevel.Company)
            .ToDictionary(l => l.Level, l => l.ScopeId ?? "");
        var shown = found.Levels.SelectMany(l => l.Planned.Select(p => p.ChangeId).Concat(l.ChangeId is { } id ? [id] : [])).ToHashSet();
        var changes = await OfPlatformAsync(store, key, market, shown, ct);
        if (company is not null)
        {
            changes.AddRange(await OfCompanyAsync(inside.ServiceProvider.GetRequiredService<CompanySettingsContext>(), key, scopesHere, shown, ct));
        }

        var people = new Dictionary<RecordId, string?>();
        foreach (var person in changes.Select(c => c.ActorId).OfType<RecordId>().Distinct())
        {
            people[person] = await names.FindAsync(person, ct);
        }

        SetBy By(ISettingChange change) => new(change.Id, change.CreatedAt, change.ActorId is { } actor ? people[actor] : null, change.Reason);
        var byId = changes.ToDictionary(c => c.Id);
        SetBy? Find(RecordId? id) => id is { } known && byId.TryGetValue(known, out var change) ? By(change) : null;
        var scopeNames = await NamesAsync(store, found.Levels, company, ct);
        var history = changes.OrderByDescending(c => c.Id)
            .SelectMany(c => SettingJson.Read<ChangedItem[]>(JsonElement.Parse(c.Items)).Where(i => i.Key == key && scopesHere.TryGetValue(i.Level, out var scope) && scope == i.ScopeId)
                .Select(i => new HistoryLine(
                    i.Op, i.Level, i.ScopeId.Length == 0 ? null : i.ScopeId, scopeNames.GetValueOrDefault(i.Level), i.Old, i.New, c.EffectiveFrom,
                    c.State == ChangeState.Scheduled && c.EffectiveFrom <= now ? ChangeState.Applied : c.State, By(c))))
            .Take(HistoryLength).ToList();
        return new ValueExplained(definition, found.InForce.Value, found.InForce.Source, found.InForce.LockedBy)
        {
            CanChange = MayChange(definition, asked, found.InForce.LockedBy) && await permissions.CanAsync(ChangeService.Permission, ct),
            NextChange = NextChange(resolver, key, place, now),
            Range = platform.RangeAt(key, market, now),
            OwnRange = asked.TenantId is null ? platform.Policies.InForce(new Slot(key, asked.Level, asked.MarketCode ?? ""), now)?.Range : null,
            TimeZone = company?.TimeZone, History = history,
            Levels =
            [
                .. found.Levels.Select(l => new LevelExplained(
                    l.Level, l.ScopeId, scopeNames.GetValueOrDefault(l.Level), l.Value, l.IsLocked, l.IsRangeException, l.InForce, Find(l.ChangeId),
                    [.. l.Planned.Select(p => new PlannedExplained(p.Value, p.From, Find(p.ChangeId)))])),
            ],
            Options = definition.Kind == SettingKind.List ? ListResolver.Combine(platform, own, facts, key, place, now) : [],
        };
    }

    /// <summary>The first planned time at which another value is in force. A planned value under a lock changes nothing.</summary>
    internal static DateTime? NextChange(Resolver resolver, string key, SettingPlace place, DateTime now)
    {
        var found = resolver.Explain(key, place, now);
        return found.Levels.SelectMany(l => l.Planned).Select(p => p.From).Distinct().Order().Select(d => (DateTime?)d)
            .FirstOrDefault(d => !JsonElement.DeepEquals(resolver.Find(key, place, d!.Value).Value, found.InForce.Value));
    }

    /// <summary>A place of its own can change it when the level is allowed, no level above it has a lock, and the person may.</summary>
    public bool MayChange(Definition definition, AskedPlace asked, SettingLevel? lockedBy)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(asked);
        var isAdmin = call is { ActorKind: ActorKind.User, Company.IsPlatform: true };
        var level = asked.BranchId is not null ? SettingLevel.Branch : asked.LegalEntityId is not null ? SettingLevel.LegalEntity : asked.Level;
        return !call.ReadOnly && definition.Allows(level) && !(lockedBy < level) && (isAdmin || definition.ChangeableBy == SettingOwner.AdminAccount);
    }

    private async Task<string?> NeedMarketAsync(PlatformSettings platform, AskedPlace asked, CancellationToken ct)
    {
        if (asked.MarketCode is not { } market)
        {
            return null;
        }

        return platform.Markets.Contains(market) || (await companies.ListAsync(ct)).Any(c => c.MarketCode == market) ? market : throw new DomainException(ErrorCode.NotFound);
    }

    private static async Task<List<ISettingChange>> OfPlatformAsync(PlatformSettingsContext store, string key, string? market, HashSet<RecordId> shown, CancellationToken ct)
    {
        var last = await store.Values.AsNoTracking()
            .Where(v => v.Key == key && (v.Level == SettingLevel.Platform || (v.Level == SettingLevel.Market && v.ScopeId == market))).Select(v => v.ChangeId)
            .Union(store.Policies.Where(p => p.Key == key && (p.Level == SettingLevel.Platform || (p.Level == SettingLevel.Market && p.ScopeId == market))).Select(p => p.ChangeId))
            .OrderByDescending(id => id).Take(HistoryLength).ToListAsync(ct);
        var ids = last.Concat(shown).ToHashSet();
        return [.. await store.Changes.AsNoTracking().Where(c => ids.Contains(c.Id)).ToListAsync(ct)];
    }

    private static async Task<IEnumerable<ISettingChange>> OfCompanyAsync(
        CompanySettingsContext store, string key, Dictionary<SettingLevel, string> scopes, HashSet<RecordId> shown, CancellationToken ct)
    {
        var last = new List<RecordId>();
        foreach (var (level, scope) in scopes.Where(s => s.Key >= SettingLevel.Company))
        {
            last.AddRange(await store.Values.AsNoTracking().Where(v => v.Key == key && v.Level == level && v.ScopeId == scope).Select(v => v.ChangeId)
                .OrderByDescending(id => id).Take(HistoryLength).ToListAsync(ct));
        }

        var ids = last.Concat(shown).ToHashSet();
        return await store.Changes.AsNoTracking().Where(c => ids.Contains(c.Id)).ToListAsync(ct);
    }

    private static async Task<Dictionary<SettingLevel, Text2>> NamesAsync(
        PlatformSettingsContext store, IReadOnlyList<LevelValue> levels, CompanyRecord? company, CancellationToken ct)
    {
        var found = new Dictionary<SettingLevel, Text2>();
        foreach (var level in levels.Where(l => l.ScopeId is not null))
        {
            var name = level.Level switch
            {
                SettingLevel.Market => await store.Markets.AsNoTracking().Where(m => m.Code == level.ScopeId).Select(m => new Text2(m.NameAr, m.NameEn)).SingleOrDefaultAsync(ct),
                SettingLevel.BusinessType or SettingLevel.Profile => await OfSetAsync(store, RecordId.Parse(level.ScopeId!, CultureInfo.InvariantCulture), ct),
                SettingLevel.Company => company?.Name,
                // The legal entities and the branches belong to feature 002, which has no names yet.
                _ => null,
            };
            if (name is not null)
            {
                found[level.Level] = name;
            }
        }

        return found;
    }

    private static Task<Text2?> OfSetAsync(PlatformSettingsContext store, RecordId version, CancellationToken ct) =>
        store.SetVersions.AsNoTracking().Where(v => v.Id == version).Join(store.Sets, v => v.SetId, s => s.Id, (_, s) => new Text2(s.NameAr, s.NameEn)).SingleOrDefaultAsync(ct);
}
