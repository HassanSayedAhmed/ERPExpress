using System.Collections.Frozen;
using System.Data;
using System.Text.Json;
using Erp.Configuration.Catalogue.Data;
using Erp.Configuration.Catalogue.Lists.Data;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Configuration.Resolution.Data;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Microsoft.EntityFrameworkCore;

namespace Erp.Configuration.Resolution;

/// <summary>Reads what the platform store says.</summary>
public sealed class PlatformSettingsReader(PlatformSettingsContext db)
{
    /// <summary>
    /// It waits for a change that is being saved now. That change took its start time after its lock, so an answer never
    /// misses a change that has started already.
    /// </summary>
    public Task<long> VersionAsync(CancellationToken ct) => db.Versions
        .FromSql($"select * from plat.ConfigVersion with (readcommittedlock) where Scope = {SqlCode.Of(PlatformConfigVersion.OnlyScope)}")
        .AsNoTracking().Select(v => v.Version).SingleOrDefaultAsync(ct);

    /// <param name="ct">To stop.</param>
    /// <param name="withVersion">False for a change that holds the row of the version itself: it would wait for itself.</param>
    public async Task<PlatformSettings> ReadAsync(CancellationToken ct, bool withVersion = true)
    {
        // The version first. If a change comes between the two reads, the next check sees a newer version and reads again.
        var version = withVersion ? await VersionAsync(ct) : 0;
        var definitions = await db.Definitions.AsNoTracking().Where(d => d.Status == SettingStatus.Published).ToListAsync(ct);
        var values = await db.Values.AsNoTracking().Where(v => v.CancelledAt == null).ToListAsync(ct);
        var sets = await db.CompanySets.AsNoTracking().Where(s => s.CancelledAt == null).ToListAsync(ct);
        var setValues = await db.SetValues.AsNoTracking()
            .Where(v => db.SetVersions.Any(s => s.Id == v.VersionId && s.Status == SetVersionStatus.Published)).ToListAsync(ct);
        var features = await db.Features.AsNoTracking().ToListAsync(ct);
        var lists = await db.Lists.AsNoTracking().Where(l => db.Definitions.Any(d => d.Key == l.Key && d.Status == SettingStatus.Published)).ToListAsync(ct);
        var items = await db.Items.AsNoTracking().ToListAsync(ct);
        var states = await db.ItemStates.AsNoTracking().Where(s => s.CancelledAt == null).ToListAsync(ct);
        var policies = await db.Policies.AsNoTracking().Where(p => p.CancelledAt == null).ToListAsync(ct);
        var markets = await db.Markets.AsNoTracking().Select(m => m.Code).ToListAsync(ct);
        return new PlatformSettings
        {
            Version = version,
            Markets = markets.ToFrozenSet(StringComparer.Ordinal),
            Definitions = definitions.Select(Read).ToFrozenDictionary(d => d.Key, StringComparer.Ordinal),
            Values = new(values.Select(RowReader.Value)),
            SetValues = setValues.GroupBy(v => v.VersionId).ToFrozenDictionary(
                g => g.Key,
                g => g.ToFrozenDictionary(v => v.Key, v => new TimedValue(v.VersionId, RowReader.Json(v.Value), v.IsLocked, DateTime.UnixEpoch, null), StringComparer.Ordinal)),
            CompanySets = sets.GroupBy(s => (s.TenantId, s.Kind)).ToFrozenDictionary(
                g => g.Key, g => g.OrderBy(s => s.EffectiveFrom).ThenBy(s => s.Id).Select(s => new TimedSet(s.Id, s.VersionId, s.EffectiveFrom, s.ChangeId)).ToArray()),
            Features = features.ToFrozenDictionary(
                f => f.Key, f => new FeatureFacts(f.Key, f.ParentKey, f.SwitchKey, RowReader.Read<string[]>(f.Needs), f.Module, f.IsProtected), StringComparer.Ordinal),
            Lists = lists.ToFrozenDictionary(
                l => l.Key, l => new ListFacts(l.Key, l.MustHaveActive, l.AllowsAdding, RowReader.Read<FieldItem[]>(l.ItemSchema)), StringComparer.Ordinal),
            Items = items.Select(RowReader.Item).ToLookup(i => i.ListKey, StringComparer.Ordinal),
            ItemStates = new(states.Select(RowReader.State)),
            Policies = new(policies.Select(p => (
                new Slot(p.Key, p.Level, p.ScopeId), new TimedPolicy(p.Id, p.Range is null ? null : RowReader.Read<ValueRange>(p.Range), p.EffectiveFrom, p.ChangeId)))),
        };
    }

    public static Definition Read(SettingDefinition row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new Definition(row.Key, row.Kind, RowReader.Json(row.DefaultValue!)!.Value, row.MostGeneralLevel, row.MostSpecificLevel)
        {
            CatalogueId = row.CatalogueId, Module = row.Module, Group = row.Group, Name = new Text2(row.NameAr, row.NameEn),
            Effect = new Text2(row.EffectAr, row.EffectEn), Example = new Text2(row.ExampleAr, row.ExampleEn), SortOrder = row.SortOrder,
            DependsOn = RowReader.Read<string[]>(row.DependsOn),
            Shape = RowReader.Read<ValueShape>(row.ValueSchema), Range = RowReader.Read<ValueRange>(row.Range), AllowsLegalEntity = row.AllowsLegalEntity,
            RecordTypes = RowReader.Read<string[]>(row.RecordTypes), ChangeRule = row.ChangeRule, ChangeableBy = row.ChangeableBy, ForScreens = row.ForScreens,
        };
    }
}

/// <summary>Reads what the store of the company of the call says.</summary>
public sealed class CompanySettingsReader(CompanySettingsContext db)
{
    /// <param name="ct">To stop.</param>
    /// <param name="withVersion">False for a change that holds the row of the version itself.</param>
    public async Task<CompanySettings> ReadAsync(CancellationToken ct, bool withVersion = true)
    {
        var version = withVersion
            ? await db.Versions
                .FromSql($"select * from cfg.ConfigVersion with (readcommittedlock) where Scope = {SqlCode.Of(CompanyConfigVersion.OnlyScope)}")
                .AsNoTracking().Select(v => v.Version).SingleOrDefaultAsync(ct)
            : 0;
        var values = await db.Values.AsNoTracking().Where(v => v.CancelledAt == null).ToListAsync(ct);
        var items = await db.Items.AsNoTracking().ToListAsync(ct);
        var states = await db.ItemStates.AsNoTracking().Where(s => s.CancelledAt == null).ToListAsync(ct);
        return new CompanySettings
        {
            Version = version,
            Values = new(values.Select(RowReader.Value)),
            Items = items.Select(RowReader.Item).ToLookup(i => i.ListKey, StringComparer.Ordinal),
            ItemStates = new(states.Select(RowReader.State)),
        };
    }
}

/// <summary>Reads the settings of every company at once, through the named queries of the base (T-05).</summary>
public sealed class EveryCompanyReader(CrossCompanyReader reader)
{
    public async Task<IReadOnlyDictionary<int, long>> VersionsAsync(string store, CancellationToken ct) =>
        (await reader.SettingVersionsAsync(store, ct)).ToDictionary(v => v.TenantId, v => v.Version);

    /// <summary>A company that is not in the answer has nothing of its own. The version is not read: it is not needed here.</summary>
    public async Task<IReadOnlyDictionary<int, CompanySettings>> ReadAsync(string store, CancellationToken ct)
    {
        var values = (await reader.SettingValuesAsync(store, ct)).ToLookup(v => v.TenantId);
        var items = (await reader.OptionItemsAsync(store, ct)).ToLookup(i => i.TenantId);
        var states = (await reader.OptionStatesAsync(store, ct)).ToLookup(s => s.TenantId);
        return values.Select(v => v.Key).Concat(items.Select(i => i.Key)).Concat(states.Select(s => s.Key)).Distinct().ToDictionary(t => t, t => new CompanySettings
        {
            Values = new(values[t].Select(v => (
                new Slot(v.Key, Level(v.Level), v.ScopeId), new TimedValue(v.Id, RowReader.Json(v.Value), v.IsLocked, v.EffectiveFrom, v.ChangeId) { IsRangeException = v.IsRangeException }))),
            Items = items[t].Select(i => new ItemFacts(i.Id, i.ListKey, Level(i.Level), i.ScopeId, i.Code, new Text2(i.NameAr, i.NameEn), RowReader.Json(i.Fields)!.Value))
                .ToLookup(i => i.ListKey, StringComparer.Ordinal),
            ItemStates = new(states[t].Select(s => (
                Slot.Of(s.ItemId, Level(s.Level), s.ScopeId),
                new TimedState(s.Id, s.State is null ? null : Enum.Parse<OptionStatus>(s.State), s.SortOrder, s.NameAr, s.NameEn, s.IsLocked, s.EffectiveFrom, s.ChangeId)))),
        });
    }

    private static SettingLevel Level(string text) => Enum.Parse<SettingLevel>(text);
}

/// <summary>Turns rows of either store into rows in memory.</summary>
internal static class RowReader
{
    public static (Slot Slot, TimedValue Row) Value(ISettingValue v) =>
        (new Slot(v.Key, v.Level, v.ScopeId), new TimedValue(v.Id, Json(v.Value), v.IsLocked, v.EffectiveFrom, v.ChangeId) { IsRangeException = v.IsRangeException });

    public static (Slot Slot, TimedState Row) State(IOptionState s) =>
        (Slot.Of(s.ItemId, s.Level, s.ScopeId), new TimedState(s.Id, s.State, s.SortOrder, s.NameAr, s.NameEn, s.IsLocked, s.EffectiveFrom, s.ChangeId));

    public static ItemFacts Item(IOptionItem i) => new(i.Id, i.ListKey, i.Level, i.ScopeId, i.Code, new Text2(i.NameAr, i.NameEn), Json(i.Fields)!.Value);

    public static JsonElement? Json(string? text) => text is null ? null : JsonElement.Parse(text);

    public static T Read<T>(string json) => SettingJson.Read<T>(JsonElement.Parse(json));
}
