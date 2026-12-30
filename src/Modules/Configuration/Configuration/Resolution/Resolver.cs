using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.SettingSets.Data;

namespace Erp.Configuration.Resolution;

/// <summary>
/// The algorithm of settings-resolution §2, for one company. It walks from the default to the most specific level, takes the
/// row in force of each one, and stops at the first lock. So the higher of two locks wins (FR-021).
/// </summary>
public sealed class Resolver(PlatformSettings platform, CompanySettings company, CompanyFacts facts)
{
    /// <param name="key">The setting.</param>
    /// <param name="place">The legal entity and the branch, if known.</param>
    /// <param name="at">The time that is asked about.</param>
    /// <param name="ofRecord">The rows of the record in the order of their start, if the place is a record.</param>
    public ValueInForce<JsonElement> Find(string key, SettingPlace place, DateTime at, IReadOnlyList<TimedValue>? ofRecord = null)
    {
        ArgumentNullException.ThrowIfNull(place);
        var definition = platform.Define(key);
        var result = new ValueInForce<JsonElement>(definition.Default, SettingLevel.Default, null, null);
        for (var level = SettingLevel.Platform; level <= SettingLevel.Record; level++)
        {
            if (RowAt(definition, level, place, at, ofRecord) is not { Value: { } value } row)
            {
                continue;
            }

            result = new ValueInForce<JsonElement>(value, level, row.ChangeId, row.IsLocked ? level : null);
            if (row.IsLocked)
            {
                break;
            }
        }

        return result;
    }

    /// <summary>The value of every level, also of the ones that a lock stops, and what starts later (FR-022).</summary>
    public SettingExplained Explain(string key, SettingPlace place, DateTime at, IReadOnlyList<TimedValue>? ofRecord = null)
    {
        ArgumentNullException.ThrowIfNull(place);
        var definition = platform.Define(key);
        var found = Find(key, place, at, ofRecord);
        var levels = new List<LevelValue> { new(SettingLevel.Default, null, definition.Default, false, found.Source == SettingLevel.Default, null, []) };
        for (var level = SettingLevel.Platform; level <= SettingLevel.Record; level++)
        {
            if (!definition.Allows(level) || ScopeOf(level, place, at) is not { } scope)
            {
                continue;
            }

            var row = RowAt(definition, level, place, at, ofRecord);
            levels.Add(new LevelValue(
                level, scope.Length == 0 ? null : scope, row?.Value, row?.IsLocked ?? false, found.Source == level, row?.Value is null ? null : row.ChangeId,
                [.. Planned(definition, level, place, at, ofRecord)]) { IsRangeException = row is { Value: not null, IsRangeException: true } });
        }

        return new SettingExplained(key, found, levels);
    }

    /// <summary>The market code, the version of the set, or the id of the place. Null when the place has no such level.</summary>
    public string? ScopeOf(SettingLevel level, SettingPlace place, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(place);
        return level switch
        {
            SettingLevel.Platform => "",
            SettingLevel.Market => facts.MarketCode,
            SettingLevel.BusinessType => SetAt(SetKind.BusinessType, at)?.VersionId.ToString(),
            SettingLevel.Profile => SetAt(SetKind.Profile, at)?.VersionId.ToString(),
            SettingLevel.Company => facts.TenantId is null ? null : facts.ScopeId,
            SettingLevel.LegalEntity => place.LegalEntityId?.ToString(),
            SettingLevel.Branch => place.BranchId?.ToString(),
            SettingLevel.Record => place.Record?.Id.ToString(),
            _ => null,
        };
    }

    private TimedValue? RowAt(Definition definition, SettingLevel level, SettingPlace place, DateTime at, IReadOnlyList<TimedValue>? ofRecord)
    {
        if (!definition.Allows(level) || ScopeOf(level, place, at) is not { } scope)
        {
            return null;
        }

        return level switch
        {
            SettingLevel.Platform or SettingLevel.Market => platform.Values.InForce(new Slot(definition.Key, level, scope), at),
            SettingLevel.BusinessType => OfSet(SetAt(SetKind.BusinessType, at), definition.Key),
            SettingLevel.Profile => OfSet(SetAt(SetKind.Profile, at), definition.Key),
            SettingLevel.Record => definition.RecordTypes.Contains(place.Record!.Kind)
                ? (ofRecord ?? throw new InvalidOperationException("Read the values of the record first.")).InForce(at)
                : null,
            _ => company.Values.InForce(new Slot(definition.Key, level, scope), at),
        };
    }

    private IEnumerable<PlannedValue> Planned(Definition definition, SettingLevel level, SettingPlace place, DateTime at, IReadOnlyList<TimedValue>? ofRecord)
    {
        var scope = ScopeOf(level, place, at) ?? "";
        var rows = level switch
        {
            SettingLevel.Platform or SettingLevel.Market => platform.Values.After(new Slot(definition.Key, level, scope), at),
            SettingLevel.BusinessType => SetsAfter(SetKind.BusinessType, definition.Key, at),
            SettingLevel.Profile => SetsAfter(SetKind.Profile, definition.Key, at),
            SettingLevel.Record => ofRecord!.Where(r => r.From > at),
            _ => company.Values.After(new Slot(definition.Key, level, scope), at),
        };
        return rows.Select(r => new PlannedValue(r.Value, r.From, r.ChangeId!.Value));
    }

    private TimedSet? SetAt(SetKind kind, DateTime at) =>
        facts.TenantId is { } tenant && platform.CompanySets.TryGetValue((tenant, kind), out var sets) ? sets.InForce(at) : null;

    /// <summary>The change behind a value of a set is the one that put the company on it.</summary>
    private TimedValue? OfSet(TimedSet? set, string key) =>
        set is not null && platform.SetValues.TryGetValue(set.VersionId, out var values) && values.TryGetValue(key, out var value)
            ? value with { From = set.From, ChangeId = set.ChangeId }
            : null;

    private IEnumerable<TimedValue> SetsAfter(SetKind kind, string key, DateTime at) =>
        facts.TenantId is { } tenant && platform.CompanySets.TryGetValue((tenant, kind), out var sets)
            ? sets.Where(s => s.From > at).Select(s => OfSet(s, key) ?? new TimedValue(s.Id, null, false, s.From, s.ChangeId))
            : [];
}
