using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json;
using Erp.Configuration.Catalogue.Lists;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Values;

namespace Erp.Configuration.Resolution;

/// <summary>
/// Every value of one company in memory (C-08). It is right from <see cref="StartedAt"/> until <see cref="ValidUntil"/>, the
/// next planned change. Then a new one is made from the same rows, without the database, so a planned change starts on time
/// even when the worker or the store is stopped (C-04). It is never edited.
/// </summary>
public sealed class SettingsSnapshot
{
    private readonly Resolver _resolver;
    private readonly FrozenDictionary<string, ValueInForce<JsonElement>> _values;
    private readonly ConcurrentDictionary<string, IReadOnlyList<Option>> _lists = new(StringComparer.Ordinal);

    public SettingsSnapshot(PlatformSettings platform, CompanySettings company, CompanyFacts facts, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(platform);
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(facts);
        (Platform, Company, Facts) = (platform, company, facts);
        var starts = Starts(platform, company, facts);
        StartedAt = starts.Where(s => s <= at).DefaultIfEmpty(DateTime.UnixEpoch).Max();
        ValidUntil = starts.Where(s => s > at).DefaultIfEmpty(DateTime.MaxValue).Min();
        _resolver = new Resolver(platform, company, facts);
        _values = platform.Definitions.Keys.ToFrozenDictionary(k => k, k => _resolver.Find(k, SettingPlace.Platform, at), StringComparer.Ordinal);
        Version = string.Create(CultureInfo.InvariantCulture, $"{platform.Version}.{company.Version}.{new DateTimeOffset(StartedAt).ToUnixTimeMilliseconds():x}");
    }

    public PlatformSettings Platform { get; }

    public CompanySettings Company { get; }

    public CompanyFacts Facts { get; }

    /// <summary>The last change that started.</summary>
    public DateTime StartedAt { get; }

    /// <summary>The next planned change.</summary>
    public DateTime ValidUntil { get; }

    /// <summary>For <c>X-Config-Version</c>. It moves with each saved change and with each planned one that starts. It says nothing else.</summary>
    public string Version { get; }

    public bool IsRightAt(DateTime time) => time >= StartedAt && time < ValidUntil;

    /// <summary>The value for the company, a legal entity or a branch. For a record, use <see cref="FindAt"/>: its rows are not here.</summary>
    public ValueInForce<JsonElement> Find(string key, SettingPlace place)
    {
        ArgumentNullException.ThrowIfNull(place);
        return place is { LegalEntityId: null, BranchId: null, Record: null } && _values.TryGetValue(key, out var found)
            ? found
            : _resolver.Find(key, place, StartedAt);
    }

    public ValueInForce<JsonElement> FindAt(string key, SettingPlace place, DateTime at, IReadOnlyList<TimedValue>? ofRecord = null) =>
        _resolver.Find(key, place, at, ofRecord);

    public SettingExplained Explain(string key, SettingPlace place, DateTime at, IReadOnlyList<TimedValue>? ofRecord = null) =>
        _resolver.Explain(key, place, at, ofRecord);

    public IReadOnlyList<Option> Options(string listKey, SettingPlace place)
    {
        ArgumentNullException.ThrowIfNull(place);
        return place is { LegalEntityId: null, BranchId: null }
            ? _lists.GetOrAdd(listKey, key => ListResolver.Combine(Platform, Company, Facts, key, SettingPlace.Platform, StartedAt))
            : ListResolver.Combine(Platform, Company, Facts, listKey, place, StartedAt);
    }

    /// <summary>Each time that something of this company starts, in any order.</summary>
    public static IReadOnlySet<DateTime> Starts(PlatformSettings platform, CompanySettings company, CompanyFacts facts)
    {
        ArgumentNullException.ThrowIfNull(platform);
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(facts);
        bool Touches(Slot slot) => slot.Level is SettingLevel.Default or SettingLevel.Platform || (slot.Level == SettingLevel.Market && slot.ScopeId == facts.MarketCode);
        var starts = platform.Values.All.Where(v => Touches(v.Slot)).Select(v => v.Row.From)
            .Concat(platform.ItemStates.All.Where(s => Touches(s.Slot)).Select(s => s.Row.From))
            .Concat(company.Values.All.Select(v => v.Row.From))
            .Concat(company.ItemStates.All.Select(s => s.Row.From));
        if (facts.TenantId is { } tenant)
        {
            foreach (var kind in Enum.GetValues<SetKind>())
            {
                starts = starts.Concat(platform.CompanySets.TryGetValue((tenant, kind), out var sets) ? sets.Select(s => s.From) : []);
            }
        }

        return starts.ToHashSet();
    }
}

/// <summary>The settings of one place at one time, for a rule or for a record that is being made.</summary>
public sealed class SettingsView(PlatformSettings platform, CompanySettings company, CompanyFacts facts, SettingPlace place, DateTime at) : ISettingsView
{
    private readonly Resolver _resolver = new(platform, company, facts);

    public DateTime At => at;

    public PlatformSettings Platform => platform;

    public IReadOnlyCollection<FeatureNow> Features => [.. platform.Features.Values.Select(f => new FeatureNow(f.Key, f.SwitchKey, f.Needs, IsOn(f.Key)))];

    public IReadOnlyCollection<ListNow> Lists => [.. platform.Lists.Values.Select(l => new ListNow(l.Key, l.MustHaveActive, l.Fields.ToDictionary(f => f.Name, f => new Text2(f.NameAr, f.NameEn))))];

    public bool Has(string key) => platform.Definitions.ContainsKey(key);

    public T Get<T>(SettingKey<T> key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return SettingJson.Read<T>(Raw(key.Key).Value);
    }

    public ValueInForce<JsonElement> Raw(string key) => _resolver.Find(key, place, at);

    public Text2 NameOf(string key) => platform.Define(key).Name;

    public bool OnlyGrows(string key) => platform.Define(key).ChangeRule == ChangeRule.IncreaseOnly;

    public bool IsOn(string feature) => FeatureTree.IsOn(platform, feature, key => Raw(key).Value);

    public IReadOnlyList<Option> AllOptions(string listKey) => ListResolver.Combine(platform, company, facts, listKey, place, at);
}

internal static class FeatureTree
{
    /// <summary>On, together with everything above it.</summary>
    public static bool IsOn(PlatformSettings platform, string feature, Func<string, JsonElement> read)
    {
        for (var key = feature; key is not null;)
        {
            var facts = platform.Features.TryGetValue(key, out var found)
                ? found
                : throw new KeyNotFoundException($"The feature «{key}» is not in the catalogue. Is its module loaded, and did the Migrator run?");
            if (facts.IsProtected)
            {
                return true;
            }

            if (facts.SwitchKey is { } switchKey && !read(switchKey).GetBoolean())
            {
                return false;
            }

            key = facts.Parent;
        }

        return true;
    }
}
