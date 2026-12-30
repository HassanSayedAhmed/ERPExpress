using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Configuration.Changes;

/// <summary>One item that passed its checks, with the row that it adds.</summary>
public sealed record PlannedItem(ChangedItem Item, SettingRecord? Record, TimedValue? Value, TimedState? State)
{
    /// <summary>The range that starts, for <see cref="ChangeOp.SetPolicy"/>.</summary>
    public TimedPolicy? Policy { get; init; }

    /// <summary>The company of the place, or only its market.</summary>
    public CompanyFacts Facts { get; init; } = CompanyFacts.Platform;

    public SettingPlace Place { get; init; } = SettingPlace.Platform;

    public Slot Slot => Item.OptionId is { } option ? Slot.Of(option, Item.Level, Item.ScopeId) : new Slot(Item.Key, Item.Level, Item.ScopeId);
}

/// <summary>
/// Checks each item of a change alone: the key, the form and the range of the value, the level, and a lock above it. What
/// settings mean together is for the rules.
/// </summary>
internal sealed class ItemPlanner(SituationReader reader, IRecordIdMaker ids)
{
    private static readonly Text2 NothingHere = new("المستوى ده مالوش قيمة خاصة بيه", "This level has no value of its own");
    private static readonly Text2 NothingUnder = new("مفيش مستوى تحته يتقفل عليه", "No level under this one can change it");
    private static readonly Text2 LockedAlready = new("مقفول من المستوى ده خلاص", "This level has locked it already");
    private static readonly Text2 NotLocked = new("مش مقفول من المستوى ده", "This level has not locked it");

    public async Task<IReadOnlyList<PlannedItem>> PlanAsync(ChangeInput input, Situation now, DateTime at, RecordId changeId, CancellationToken ct)
    {
        var planned = new List<PlannedItem>();
        foreach (var item in input.Items)
        {
            planned.Add(await PlanAsync(item, input.TenantId, now, at, changeId, ct));
        }

        // Two values for one place at one time: nobody can say which one the person meant.
        return planned.DistinctBy(p => (p.Slot, p.Item.RecordType, p.Policy is null)).Count() == planned.Count ? planned : throw new DomainException(ErrorCode.NotValid);
    }

    /// <summary>The markets that a change can touch, or that can touch it. Null: all of them. Another market never makes a preview old.</summary>
    public static IReadOnlyCollection<string>? Markets(ChangeInput input, Situation now) =>
        input.TenantId is not null ? [now.Companies[0].Facts.MarketCode ?? ""]
        : input.Items.All(i => i.Level == SettingLevel.Market) ? [.. input.Items.Select(i => i.ScopeId ?? "").Distinct()]
        : null;

    /// <summary>The rows that say what these settings are, at any level and time that can reach this place. A new or cancelled one changes the text.</summary>
    public static string Fingerprint(ChangeInput input, Situation now, IReadOnlyList<TimedValue> ofRecords)
    {
        var markets = Markets(input, now);
        var rows = new List<RecordId>(ofRecords.Select(r => r.Id));
        foreach (var name in input.Items.Select(i => i.OptionId?.ToString() ?? i.Key).Distinct())
        {
            rows.AddRange(now.Platform.Values.OfName(name, markets).Select(r => r.Id));
            rows.AddRange(now.Platform.ItemStates.OfName(name, markets).Select(r => r.Id));
            rows.AddRange(now.Platform.Policies.OfName(name, markets).Select(r => r.Id));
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
        if (item.Policy is not null && item.Op != ChangeOp.SetPolicy)
        {
            throw Refuse(ErrorCode.NotValid, definition);
        }

        var planned = item.Op switch
        {
            ChangeOp.OptionOn or ChangeOp.OptionOff => PlanOption(item, now, new Resolver(now.Platform, own, facts), own, place, scope, at, changeId),
            ChangeOp.SetPolicy => PlanPolicy(item, definition, now, scope, at, changeId),
            _ => PlanValue(
                item, definition, now, facts, own, place, scope, at, changeId,
                place.Record is { } record ? await reader.OfRecordAsync(tenantId!.Value, item.Key, record, ct) : null),
        };
        return planned with { Facts = facts, Place = place };
    }

    private PlannedItem PlanValue(
        ChangeItem item, Definition definition, Situation now, CompanyFacts facts, CompanySettings own, SettingPlace place, string scope, DateTime at, RecordId changeId,
        IReadOnlyList<TimedValue>? ofRecord)
    {
        if (definition.Kind == SettingKind.List || (item.Value is null && item.Op == ChangeOp.SetValue) || (item.Value is not null && item.Op == ChangeOp.Inherit))
        {
            throw Refuse(ErrorCode.NotValid, definition);
        }

        if (item.Value is { } asked && ValueCheck.Find(definition.Kind, definition.Shape, definition.Range, asked) is { } fault)
        {
            throw Refuse(fault.IsRange ? SettingErrors.ValueOutOfRange : ErrorCode.NotValid, definition, fault.Message);
        }

        var old = new Resolver(now.Platform, own, facts).Find(item.Key, place, at, ofRecord);
        if (old.LockedBy < item.Level)
        {
            throw Refuse(SettingErrors.LevelLocked, definition);
        }

        var slot = new Slot(item.Key, item.Level, scope);
        var table = item.Level >= SettingLevel.Company ? own.Values : now.Platform.Values;
        var here = ofRecord is null ? table.InForce(slot, at) : ofRecord.InForce(at);
        // A lock of this level stays: only «قفل», «فك القفل» and «ارجع للموروث» change it.
        var (value, isLocked) = (item.Value, here?.IsLocked ?? false);
        switch (item.Op)
        {
            case ChangeOp.Inherit:
                (value, isLocked) = here?.Value is null ? throw Refuse(ErrorCode.NotValid, definition, NothingHere) : ((JsonElement?)null, false);
                break;
            case ChangeOp.Lock:
                if (!Enum.GetValues<SettingLevel>().Any(l => l > item.Level && definition.Allows(l)))
                {
                    throw Refuse(SettingErrors.LevelNotAllowed, definition, NothingUnder);
                }

                // Without a value of its own, the level keeps the one that is in force there now.
                (value, isLocked) = isLocked && value is null ? throw Refuse(ErrorCode.NotValid, definition, LockedAlready) : (value ?? old.Value, true);
                break;
            case ChangeOp.Unlock:
                (value, isLocked) = isLocked ? (value ?? here!.Value, false) : throw Refuse(ErrorCode.NotValid, definition, NotLocked);
                break;
        }

        // A planned row carries the lock as it was when it was planned, so it would undo this one on its day.
        if (isLocked != (here?.IsLocked ?? false) && table.After(slot, at).Any())
        {
            throw Refuse(SettingErrors.PlannedChangeFirst, definition);
        }

        var row = new TimedValue(ids.Next(), value, isLocked, at, changeId) { IsRangeException = value is not null && item.Value is null && here?.IsRangeException == true };
        return new PlannedItem(new ChangedItem(item.Op, item.Key, item.Level, scope, item.RecordType, null, old.Value, old.Source, value), place.Record, row, null);
    }

    private PlannedItem PlanPolicy(ChangeItem item, Definition definition, Situation now, string scope, DateTime at, RecordId changeId)
    {
        if (item.Value is not null || item.Policy is not { } policy)
        {
            throw Refuse(ErrorCode.NotValid, definition);
        }

        // The values of records are not looked at here, so a range would leave some of them outside without a word (T267).
        if (item.Level > SettingLevel.Market || definition.RecordTypes.Count > 0)
        {
            throw Refuse(SettingErrors.LevelNotAllowed, definition);
        }

        if (policy.Range is { } range && ValueRanges.Fault(definition, range) is { } fault)
        {
            throw Refuse(ErrorCode.NotValid, definition, fault);
        }

        var old = now.Platform.Policies.InForce(new Slot(item.Key, item.Level, scope), at)?.Range;
        if (old is null && policy.Range is null)
        {
            throw Refuse(ErrorCode.NotValid, definition, NothingHere);
        }

        JsonElement? Json(ValueRange? r) => r is null ? null : SettingJson.Write(r);
        return new PlannedItem(new ChangedItem(item.Op, item.Key, item.Level, scope, null, null, Json(old), null, Json(policy.Range)), null, null, null)
        {
            Policy = new TimedPolicy(ids.Next(), policy.Range, at, changeId),
        };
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

    internal static DomainException Refuse(ErrorCode code, Definition definition, Text2? message = null) => new(code, definition.Key)
    {
        FieldTexts = message is null ? null : new Dictionary<string, Text2> { [definition.Key] = message },
    };
}
