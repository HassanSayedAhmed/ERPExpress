using System.Collections.Frozen;
using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Ids;

namespace Erp.Configuration.UnitTests;

/// <summary>Settings of one company in the memory of a test, written like the table of settings-resolution §2.</summary>
internal sealed class Given
{
    public const int Tenant = 7;
    public const string Market = "eg";

    public static readonly DateTime Start = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
    public static readonly RecordId Entity = new(501), Branch = new(601), Product = new(701);
    private static readonly RecordId ProfileVersion = new(301), TypeVersion = new(401);

    private readonly List<Definition> _definitions = [];
    private readonly List<(Slot Slot, TimedValue Row)> _values = [];
    private readonly List<(RecordId Version, string Key, TimedValue Row)> _setValues = [];
    private readonly List<(SetKind Kind, TimedSet Row)> _sets =
    [
        (SetKind.Profile, new TimedSet(new(1), ProfileVersion, Start, new(1))), (SetKind.BusinessType, new TimedSet(new(2), TypeVersion, Start, new(2))),
    ];

    private long _next = 1000;

    public List<TimedValue> OfProduct { get; } = [];

    public Given Setting(Definition definition)
    {
        _definitions.Add(definition);
        return this;
    }

    /// <summary>ST-063: a limit from the market to the company, 3 at the start.</summary>
    public Given Attempts() => Setting(new Definition("attempts", SettingKind.Limit, Json(3), SettingLevel.Market, SettingLevel.Company));

    /// <summary>ST-092: from the business type to the product.</summary>
    public Given Tracking() => Setting(new Definition("tracking", SettingKind.Choice, Json("none"), SettingLevel.BusinessType, SettingLevel.Record) { RecordTypes = ["product"] });

    /// <param name="level">Where it is set.</param>
    /// <param name="key">The setting.</param>
    /// <param name="value">Null is «ارجع للموروث».</param>
    /// <param name="locked">The levels under it only read.</param>
    /// <param name="from">The start. Without it, the first day.</param>
    public Given Value(SettingLevel level, string key, object? value, bool locked = false, DateTime? from = null)
    {
        var id = new RecordId(++_next);
        var row = new TimedValue(id, value is null ? null : Json(value), locked, from ?? Start, new RecordId(id.Value + 100_000));
        switch (level)
        {
            case SettingLevel.Profile: _setValues.Add((ProfileVersion, key, row)); break;
            case SettingLevel.BusinessType: _setValues.Add((TypeVersion, key, row)); break;
            case SettingLevel.Record: OfProduct.Add(row); break;
            default:
                _values.Add((new Slot(key, level, level switch
                {
                    SettingLevel.Platform => "", SettingLevel.Market => Market, SettingLevel.Company => "7",
                    SettingLevel.LegalEntity => Entity.ToString(), _ => Branch.ToString(),
                }), row));
                break;
        }

        return this;
    }

    public Given Set(SetKind kind, RecordId version, DateTime from)
    {
        _sets.Add((kind, new TimedSet(new(++_next), version, from, new(_next + 100_000))));
        return this;
    }

    public Given SetValue(RecordId version, string key, object value, bool locked = false)
    {
        _setValues.Add((version, key, new TimedValue(version, Json(value), locked, Start, null)));
        return this;
    }

    public PlatformSettings Platform => new()
    {
        Definitions = _definitions.ToFrozenDictionary(d => d.Key),
        Values = new(_values.Where(v => v.Slot.Level < SettingLevel.Company)),
        SetValues = _setValues.GroupBy(v => v.Version).ToFrozenDictionary(g => g.Key, g => g.ToFrozenDictionary(v => v.Key, v => v.Row)),
        CompanySets = _sets.GroupBy(s => (Tenant, s.Kind)).ToFrozenDictionary(g => g.Key, g => g.Select(s => s.Row).OrderBy(s => s.From).ThenBy(s => s.Id).ToArray()),
    };

    public CompanySettings Company => new() { Values = new(_values.Where(v => v.Slot.Level >= SettingLevel.Company)) };

    public CompanyFacts Facts { get; } = new(Tenant, Market);

    public SettingsSnapshot Snapshot(DateTime at) => new(Platform, Company, Facts, at);

    public Resolver Resolver => new(Platform, Company, Facts);

    public static SettingPlace Here { get; } = SettingPlace.Of(Tenant);

    public static SettingPlace OnProduct { get; } = Here with { Record = new SettingRecord("product", Product) };

    public static JsonElement Json(object value) => JsonSerializer.SerializeToElement(value, SettingJson.Options);
}
