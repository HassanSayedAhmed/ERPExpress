using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Configuration.Changes;

/// <summary>One item that passed its checks, with the row that it adds.</summary>
public sealed record PlannedItem(ChangedItem Item, SettingRecord? Record, TimedValue? Value, TimedState? State)
{
    public Slot Slot => Item.OptionId is { } option ? Slot.Of(option, Item.Level, Item.ScopeId) : new Slot(Item.Key, Item.Level, Item.ScopeId);
}

/// <summary>
/// Checks each item of a change alone: the key, the form and the range of the value, the level, and a lock above it. What
/// settings mean together is for the rules.
/// </summary>
internal sealed class ItemPlanner(SituationReader reader, IRecordIdMaker ids)
{
    public async Task<IReadOnlyList<PlannedItem>> PlanAsync(ChangeInput input, Situation now, DateTime at, RecordId changeId, CancellationToken ct)
    {
        var planned = new List<PlannedItem>();
        foreach (var item in input.Items)
        {
            planned.Add(await PlanAsync(item, input.TenantId, now, at, changeId, ct));
        }

        // Two values for one place at one time: nobody can say which one the person meant.
        return planned.DistinctBy(p => (p.Slot, p.Item.RecordType)).Count() == planned.Count ? planned : throw new DomainException(ErrorCode.NotValid);
    }

    /// <summary>The rows that say what these settings are, at any level and time that can reach this place. A new or cancelled one changes the text.</summary>
    public static string Fingerprint(ChangeInput input, Situation now, IReadOnlyList<TimedValue> ofRecords)
    {
        var rows = new List<RecordId>(ofRecords.Select(r => r.Id));
        foreach (var name in input.Items.Select(i => i.OptionId?.ToString() ?? i.Key).Distinct())
        {
            rows.AddRange(now.Platform.Values.OfName(name).Select(r => r.Id));
            rows.AddRange(now.Platform.ItemStates.OfName(name).Select(r => r.Id));
            if (input.TenantId is not null)
            {
                rows.AddRange(now.Companies[0].Own.Values.OfName(name).Select(r => r.Id));
                rows.AddRange(now.Companies[0].Own.ItemStates.OfName(name).Select(r => r.Id));
            }
        }

        if (input.TenantId is { } tenant)
        {
            // Another contract profile or business type can say something else about them.
            rows.AddRange(now.Platform.CompanySets.Where(s => s.Key.TenantId == tenant).SelectMany(s => s.Value).Select(s => s.Id));
        }

        return Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(string.Join(',', rows.Order()))));
    }

    public async Task<IReadOnlyList<TimedValue>> OfRecordsAsync(ChangeInput input, CancellationToken ct)
    {
        var rows = new List<TimedValue>();
        foreach (var item in input.Items.Where(i => i.Level == SettingLevel.Record))
        {
            if (input.TenantId is { } tenant && item.RecordType is { } kind && RecordId.TryParse(item.ScopeId, null, out var id))
            {
                rows.AddRange(await reader.OfRecordAsync(tenant, item.Key, new SettingRecord(kind, id), ct));
            }
        }

        return rows;
    }

    private async Task<PlannedItem> PlanAsync(ChangeItem item, int? tenantId, Situation now, DateTime at, RecordId changeId, CancellationToken ct)
    {
        var definition = now.Platform.Definitions.GetValueOrDefault(item.Key) ?? throw new DomainException(ErrorCode.NotFound);
        // The values of a business type and of a contract profile change with a new version of the set, not here (C-05).
        if (!definition.Allows(item.Level) || item.Level is SettingLevel.BusinessType or SettingLevel.Profile
            || item.Level >= SettingLevel.Company != tenantId is not null
            || (item.Level == SettingLevel.Record && !definition.RecordTypes.Contains(item.RecordType ?? "")))
        {
            throw Refuse(SettingErrors.LevelNotAllowed, definition);
        }

        var (facts, own, place, scope) = Where(item, tenantId, now);
        if (item.Op != ChangeOp.SetValue)
        {
            return PlanOption(item, now, new Resolver(now.Platform, own, facts), own, place, scope, at, changeId);
        }

        var value = item.Value ?? throw Refuse(ErrorCode.NotValid, definition);
        if (ValueCheck.Find(definition.Kind, definition.Shape, definition.Range, value) is { } fault)
        {
            throw Refuse(fault.IsRange ? SettingErrors.ValueOutOfRange : ErrorCode.NotValid, definition, fault.Message);
        }

        var ofRecord = place.Record is { } record ? await reader.OfRecordAsync(tenantId!.Value, item.Key, record, ct) : null;
        var old = new Resolver(now.Platform, own, facts).Find(item.Key, place, at, ofRecord);
        if (old.LockedBy < item.Level)
        {
            throw Refuse(SettingErrors.LevelLocked, definition);
        }

        // A lock of this level stays: only «قفل» and «فك القفل» change it.
        var row = new TimedValue(ids.Next(), value, old.LockedBy == item.Level, at, changeId);
        return new PlannedItem(new ChangedItem(item.Op, item.Key, item.Level, scope, item.RecordType, null, old.Value, old.Source, value), place.Record, row, null);
    }

    private PlannedItem PlanOption(
        ChangeItem item, Situation now, Resolver resolver, CompanySettings own, SettingPlace place, string scope, DateTime at, RecordId changeId)
    {
        var definition = now.Platform.Define(item.Key);
        var facts = now.Platform.Items[item.Key].Concat(own.Items[item.Key]).FirstOrDefault(i => i.Id == item.OptionId);
        if (definition.Kind != SettingKind.List || facts is null || (facts.Level != SettingLevel.Default && resolver.ScopeOf(facts.Level, place, at) != facts.ScopeId))
        {
            throw new DomainException(ErrorCode.NotFound);
        }

        var status = OptionStatus.Off;
        TimedState? here = null;
        for (var level = SettingLevel.Default; level <= item.Level; level++)
        {
            if ((level == SettingLevel.Default ? "" : resolver.ScopeOf(level, place, at)) is not { } at1)
            {
                continue;
            }

            var states = level >= SettingLevel.Company ? own.ItemStates : now.Platform.ItemStates;
            if (states.InForce(Slot.Of(facts.Id, level, at1), at) is not { } state)
            {
                continue;
            }

            if (state.IsLocked && level < item.Level)
            {
                throw Refuse(SettingErrors.LevelLocked, definition);
            }

            status = state.Status ?? status;
            here = level == item.Level ? state : null;
        }

        if (status == OptionStatus.Archived)
        {
            throw Refuse(ErrorCode.NotValid, definition);
        }

        var next = item.Op == ChangeOp.OptionOn ? OptionStatus.On : OptionStatus.Off;
        // The row replaces the last one of this level, so it carries what that one said about the name, the order and the lock.
        var row = new TimedState(ids.Next(), next, here?.SortOrder, here?.NameAr, here?.NameEn, here?.IsLocked ?? false, at, changeId);
        return new PlannedItem(
            new ChangedItem(item.Op, item.Key, item.Level, scope, null, facts.Id, SettingJson.Write(status), null, SettingJson.Write(next)), null, null, row);
    }

    private static (CompanyFacts Facts, CompanySettings Own, SettingPlace Place, string Scope) Where(ChangeItem item, int? tenantId, Situation now)
    {
        var scope = item.ScopeId ?? "";
        switch (item.Level)
        {
            case SettingLevel.Platform:
                return (CompanyFacts.Platform, CompanySettings.Empty, SettingPlace.Platform, "");
            case SettingLevel.Market:
                return now.Platform.Markets.Contains(scope) || now.Companies.Any(c => c.Facts.MarketCode == scope)
                    ? (new CompanyFacts(null, scope), CompanySettings.Empty, SettingPlace.Platform, scope)
                    : throw new DomainException(ErrorCode.NotFound);
        }

        var company = now.Companies[0];
        var here = SettingPlace.Of(tenantId!.Value);
        if (item.Level == SettingLevel.Company)
        {
            return (company.Facts, company.Own, here, tenantId.Value.ToString(CultureInfo.InvariantCulture));
        }

        var id = RecordId.TryParse(scope, null, out var found) ? found : throw new DomainException(ErrorCode.NotValid);
        here = item.Level switch
        {
            SettingLevel.LegalEntity => here with { LegalEntityId = id },
            SettingLevel.Branch => here with { BranchId = id },
            _ => here with { Record = new SettingRecord(item.RecordType!, id) },
        };
        return (company.Facts, company.Own, here, scope);
    }

    private static DomainException Refuse(ErrorCode code, Definition definition, Text2? message = null) => new(code, definition.Key)
    {
        FieldTexts = message is null ? null : new Dictionary<string, Text2> { [definition.Key] = message },
    };
}
