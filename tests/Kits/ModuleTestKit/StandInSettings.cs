using System.Collections.Concurrent;
using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Erp.Platform.Context;

namespace Erp.TestKits;

/// <summary>
/// The settings that a test gives. <see cref="Load"/> brings the defaults of a settings.json, and <see cref="Set"/> changes one
/// for every company, for one company, or for one record. There are no levels and no planned changes: a test about those needs
/// the real service. A setting that nobody gave is an error, as in the real one.
/// </summary>
public sealed class GivenSettings
{
    private readonly ConcurrentDictionary<(string Key, int? Tenant, SettingRecord? Record), JsonElement> _values = new();
    private readonly ConcurrentDictionary<string, CatalogueItem> _items = new();
    private readonly ConcurrentDictionary<string, FeatureItem> _features = new();
    private readonly ConcurrentDictionary<string, List<Option>> _options = new();
    private readonly ConcurrentDictionary<string, AccessAnswer> _access = new();
    private long _nextId = 1;

    /// <summary>The time and the version that <see cref="ISettings.CurrentAsync"/> gives. Without a time, it is the clock of the test.</summary>
    public DateTime? AsOf { get; set; }

    public void Load(string settingsJson)
    {
        var manifest = ModuleManifest.Read(settingsJson);
        foreach (var setting in manifest.Settings)
        {
            _items[setting.Key] = setting;
            _values[(setting.Key, null, null)] = setting.Default;
        }

        foreach (var list in manifest.Lists)
        {
            _items[list.Key] = list;
            _options[list.Key] =
            [
                .. list.Items.Select(i => new Option(
                    new RecordId(Interlocked.Increment(ref _nextId)), i.Code, new Text2(i.NameAr, i.NameEn), i.StartsOff ? OptionStatus.Off : OptionStatus.On,
                    SettingLevel.Default, i.Fields ?? JsonElement.Parse("{}"), [])),
            ];
        }

        foreach (var feature in manifest.Features)
        {
            _features[feature.Key] = feature;
        }
    }

    public void Set<T>(SettingKey<T> key, T value, int? tenantId = null, SettingRecord? record = null)
    {
        ArgumentNullException.ThrowIfNull(key);
        _values[(key.Key, tenantId, record)] = SettingJson.Write(value);
    }

    /// <summary>What a person gets from a feature, for a role or an unpaid service. Without it, the switches decide.</summary>
    public void SetAccess(string feature, AccessAnswer answer) => _access[feature] = answer;

    internal AccessAnswer? AccessTo(string feature) => _access.GetValueOrDefault(feature);

    internal JsonElement Find(string key, int? tenantId, SettingRecord? record) =>
        _values.TryGetValue((key, tenantId, record), out var own) || _values.TryGetValue((key, null, record), out own)
        || _values.TryGetValue((key, tenantId, null), out own) || _values.TryGetValue((key, null, null), out own)
            ? own
            : throw new KeyNotFoundException($"The test gave no value for «{key}». Load the settings.json, or set it.");

    internal IReadOnlyList<Option> Options(string list) =>
        _options.TryGetValue(list, out var options) ? options : throw new KeyNotFoundException($"The test gave no list «{list}».");

    internal ISettingsView ViewOf(int? tenantId, SettingRecord? record = null) => new View(this, tenantId, record);

    private sealed class View(GivenSettings all, int? tenantId, SettingRecord? record) : ISettingsView
    {
        public IReadOnlyCollection<FeatureNow> Features => [.. all._features.Values.Select(f => new FeatureNow(f.Key, f.Switch, f.Needs, IsOn(f.Key)))];

        public IReadOnlyCollection<ListNow> Lists => [.. all._items.Values.OfType<ListItem>().Select(l =>
            new ListNow(l.Key, l.MustHaveActive, l.ItemFields.ToDictionary(f => f.Name, f => new Text2(f.NameAr, f.NameEn))))];

        public bool Has(string key) => all._items.ContainsKey(key) || all._values.Keys.Any(v => v.Key == key);

        public T Get<T>(SettingKey<T> key) => SettingJson.Read<T>(all.Find(key.Key, tenantId, record));

        public Text2 NameOf(string key) => all._items.TryGetValue(key, out var item) ? new Text2(item.NameAr, item.NameEn) : new Text2(key, key);

        public bool OnlyGrows(string key) => all._items.GetValueOrDefault(key) is SettingItem { ChangeRule: ChangeRule.IncreaseOnly };

        public bool IsOn(string feature)
        {
            var item = all._features.TryGetValue(feature, out var found) ? found : throw new KeyNotFoundException($"The test gave no feature «{feature}».");
            return item.Protected
                || ((item.Switch is null || Get(new SettingKey<bool>(item.Switch))) && (item.Parent is null || IsOn(item.Parent)));
        }

        public IReadOnlyList<Option> AllOptions(string listKey) => all.Options(listKey);
    }
}

internal sealed class StandInSettings(GivenSettings given, CallContext call, IClock clock) : ISettings
{
    public ValueTask<T> GetAsync<T>(SettingKey<T> key, SettingPlace? place = null, CancellationToken ct = default) =>
        ValueTask.FromResult(SettingJson.Read<T>(given.Find(key.Key, Tenant(place), place?.Record)));

    public ValueTask<IReadOnlyDictionary<RecordId, T>> GetForRecordsAsync<T>(
        SettingKey<T> key, string recordKind, IReadOnlyCollection<RecordId> ids, SettingPlace? place = null, CancellationToken ct = default) =>
        ValueTask.FromResult<IReadOnlyDictionary<RecordId, T>>(ids.Distinct().ToDictionary(
            id => id, id => SettingJson.Read<T>(given.Find(key.Key, Tenant(place), new SettingRecord(recordKind, id)))));

    public ValueTask<SettingExplained> ExplainAsync(string key, SettingPlace? place = null, CancellationToken ct = default) =>
        ValueTask.FromResult(new SettingExplained(key, new ValueInForce<JsonElement>(given.Find(key, Tenant(place), place?.Record), SettingLevel.Default, null, null), []));

    public ValueTask<T> GetAtAsync<T>(SettingKey<T> key, DateTime time, SettingPlace? place = null, CancellationToken ct = default) => GetAsync(key, place, ct);

    public ValueTask<IReadOnlyList<Option>> GetOptionsAsync(string listKey, SettingPlace? place = null, CancellationToken ct = default) =>
        ValueTask.FromResult<IReadOnlyList<Option>>([.. given.Options(listKey).Where(o => o.Status == OptionStatus.On)]);

    public ValueTask<Option?> FindOptionAsync(string listKey, RecordId id, SettingPlace? place = null, CancellationToken ct = default) =>
        ValueTask.FromResult(given.Options(listKey).SingleOrDefault(o => o.Id == id));

    public ValueTask<CurrentSettings> CurrentAsync(SettingPlace? place = null, CancellationToken ct = default) =>
        ValueTask.FromResult(new CurrentSettings(given.AsOf ?? clock.UtcNow, "0", given.ViewOf(Tenant(place), place?.Record)));

    private int? Tenant(SettingPlace? place) => place is null ? call.CompanyOrNull?.TenantId : place.TenantId;
}

internal sealed class StandInFeatureAccess(GivenSettings given, CallContext call) : IFeatureAccess
{
    private static readonly AccessAnswer Off = new(FeatureState.Hidden, AccessReason.FeatureOff);

    public ValueTask<AccessAnswer> FindAsync(string feature, CancellationToken ct = default) =>
        ValueTask.FromResult(given.AccessTo(feature) ?? (given.ViewOf(call.Company.TenantId).IsOn(feature) ? AccessAnswer.Open : Off));

    public async ValueTask NeedAsync(string feature, bool toWrite, CancellationToken ct = default)
    {
        var refusal = (await FindAsync(feature, ct)).State switch
        {
            FeatureState.Hidden => SettingErrors.FeatureUnavailable,
            FeatureState.ShownLocked => SettingErrors.FeatureLocked,
            FeatureState.ReadOnly when toWrite => SettingErrors.FeatureReadOnly,
            _ => null,
        };
        if (refusal is not null)
        {
            throw new DomainException(refusal);
        }
    }
}
