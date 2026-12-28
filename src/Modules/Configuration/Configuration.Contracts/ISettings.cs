using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Configuration.Contracts;

/// <summary>
/// The value in force (settings-resolution §3). A module reads settings here and never reads the settings tables.
/// Without a place, it is the company of the call. The answers come from memory; only the value of a record asks the database.
/// </summary>
public interface ISettings
{
    ValueTask<T> GetAsync<T>(SettingKey<T> key, SettingPlace? place = null, CancellationToken ct = default);

    /// <summary>One call for a page of records. Each id gets a value.</summary>
    ValueTask<IReadOnlyDictionary<RecordId, T>> GetForRecordsAsync<T>(
        SettingKey<T> key, string recordKind, IReadOnlyCollection<RecordId> ids, SettingPlace? place = null, CancellationToken ct = default);

    /// <summary>The value at every level, for the settings screens (FR-022).</summary>
    ValueTask<SettingExplained> ExplainAsync(string key, SettingPlace? place = null, CancellationToken ct = default);

    /// <summary>For an old order or document. The time is its <c>ConfigAt</c> (C-09).</summary>
    ValueTask<T> GetAtAsync<T>(SettingKey<T> key, DateTime time, SettingPlace? place = null, CancellationToken ct = default);

    /// <summary>The active items in order.</summary>
    ValueTask<IReadOnlyList<Option>> GetOptionsAsync(string listKey, SettingPlace? place = null, CancellationToken ct = default);

    /// <summary>One item by its id, also when it is archived or off: an old record still shows its name.</summary>
    ValueTask<Option?> FindOptionAsync(string listKey, RecordId id, SettingPlace? place = null, CancellationToken ct = default);

    /// <summary>All settings of the company as this server uses them now. A new record copies <see cref="CurrentSettings.AsOf"/> to <c>ConfigAt</c>.</summary>
    ValueTask<CurrentSettings> CurrentAsync(SettingPlace? place = null, CancellationToken ct = default);
}

/// <param name="AsOf">
/// The time that the values are right for. It can be a few seconds behind the clock, because another server may have
/// saved a change that this one has not read yet.
/// </param>
/// <param name="Version">The same text as in <c>X-Config-Version</c>.</param>
/// <param name="View">The values.</param>
public sealed record CurrentSettings(DateTime AsOf, string Version, ISettingsView View);

/// <summary>Every setting of one place at one time. It never changes, so two reads always agree.</summary>
public interface ISettingsView
{
    /// <summary>False while the module of the setting is not built. Only a rule asks this.</summary>
    bool Has(string key);

    T Get<T>(SettingKey<T> key);

    Text2 NameOf(string key);

    /// <summary>Settings that can grow and never shrink (R-06).</summary>
    bool OnlyGrows(string key);

    /// <summary>On, and so is everything above it. It says nothing about the person: ask <see cref="IFeatureAccess"/> for that.</summary>
    bool IsOn(string feature);

    IReadOnlyCollection<FeatureNow> Features { get; }

    IReadOnlyCollection<ListNow> Lists { get; }

    /// <summary>All items, with the ones that are off or archived.</summary>
    IReadOnlyList<Option> AllOptions(string listKey);
}

/// <param name="Key">The feature.</param>
/// <param name="SwitchKey">The setting that turns it on. Null for a part that has no switch.</param>
/// <param name="Needs">Features that must be on with it.</param>
/// <param name="IsOn">Now, with everything above it.</param>
public sealed record FeatureNow(string Key, string? SwitchKey, IReadOnlyList<string> Needs, bool IsOn);

/// <param name="Key">The list.</param>
/// <param name="MustHaveActive">The last item that is on cannot be turned off.</param>
/// <param name="FieldNames">The name of each field of an item, for a message.</param>
public sealed record ListNow(string Key, bool MustHaveActive, IReadOnlyDictionary<string, Text2> FieldNames);
