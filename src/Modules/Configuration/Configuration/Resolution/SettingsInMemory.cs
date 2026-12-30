using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Configuration.Resolution;

/// <summary>A key of the catalogue as the resolver and the checks need it.</summary>
public sealed record Definition(string Key, SettingKind Kind, JsonElement Default, SettingLevel From, SettingLevel To)
{
    public string CatalogueId { get; init; } = "";
    public string Module { get; init; } = "";
    public string Group { get; init; } = "";
    public Text2 Name { get; init; } = new(Key, Key);

    /// <summary>What changes for people when somebody changes it.</summary>
    public Text2 Effect { get; init; } = new("", "");
    public Text2 Example { get; init; } = new("", "");
    public int SortOrder { get; init; }
    public IReadOnlyList<string> DependsOn { get; init; } = [];
    public ValueShape Shape { get; init; } = new();
    public ValueRange Range { get; init; } = new();
    public bool AllowsLegalEntity { get; init; }
    public IReadOnlyList<string> RecordTypes { get; init; } = [];
    public ChangeRule ChangeRule { get; init; }
    public SettingOwner ChangeableBy { get; init; }
    public bool ForScreens { get; init; }

    /// <summary>The levels between the two ends are allowed too, except the legal entity, which a key must name (§1).</summary>
    public bool Allows(SettingLevel level) => level switch
    {
        SettingLevel.Default => false,
        SettingLevel.LegalEntity => AllowsLegalEntity,
        SettingLevel.Record => RecordTypes.Count > 0,
        _ => level >= From && level <= To,
    };
}

public sealed record FeatureFacts(string Key, string? Parent, string? SwitchKey, IReadOnlyList<string> Needs, string Module, bool IsProtected);

public sealed record ListFacts(string Key, bool MustHaveActive, bool AllowsAdding, IReadOnlyList<FieldItem> Fields);

public sealed record ItemFacts(RecordId Id, string ListKey, SettingLevel Level, string ScopeId, string Code, Text2 Name, JsonElement Fields);

/// <summary>What the platform store says, for every company. It is read once and never changed. A new version replaces it.</summary>
public sealed class PlatformSettings
{
    public static readonly PlatformSettings Empty = new();

    public long Version { get; init; }

    /// <summary>The codes of the markets.</summary>
    public FrozenSet<string> Markets { get; init; } = FrozenSet<string>.Empty;

    public FrozenDictionary<string, Definition> Definitions { get; init; } = FrozenDictionary<string, Definition>.Empty;

    /// <summary>Platform and market.</summary>
    public TimedTable<TimedValue> Values { get; init; } = new([]);

    /// <summary>The values of each published version of a profile or a business type.</summary>
    public FrozenDictionary<RecordId, FrozenDictionary<string, TimedValue>> SetValues { get; init; } =
        FrozenDictionary<RecordId, FrozenDictionary<string, TimedValue>>.Empty;

    /// <summary>Which version a company is on, in the order of the start.</summary>
    public FrozenDictionary<(int TenantId, SetKind Kind), TimedSet[]> CompanySets { get; init; } =
        FrozenDictionary<(int TenantId, SetKind Kind), TimedSet[]>.Empty;

    public FrozenDictionary<string, FeatureFacts> Features { get; init; } = FrozenDictionary<string, FeatureFacts>.Empty;

    public FrozenDictionary<string, ListFacts> Lists { get; init; } = FrozenDictionary<string, ListFacts>.Empty;

    public ILookup<string, ItemFacts> Items { get; init; } = NoItems;

    public TimedTable<TimedState> ItemStates { get; init; } = new([]);

    internal static readonly ILookup<string, ItemFacts> NoItems = Array.Empty<ItemFacts>().ToLookup(i => i.ListKey);

    /// <summary>The ranges that the admin made narrower, for the platform and for a market.</summary>
    public TimedTable<TimedPolicy> Policies { get; init; } = new([]);

    public Definition Define(string key) => Definitions.TryGetValue(key, out var found)
        ? found
        : throw new KeyNotFoundException($"The setting «{key}» is not in the catalogue. Is its module loaded, and did the Migrator run?");

    /// <summary>What is allowed in a market at a time: the range of the setting, narrowed by the platform and then by the market.</summary>
    public ValueRange RangeAt(string key, string? market, DateTime at)
    {
        var range = ValueRanges.Both(Define(key).Range, Policies.InForce(new Slot(key, SettingLevel.Platform, ""), at)?.Range);
        return market is null ? range : ValueRanges.Both(range, Policies.InForce(new Slot(key, SettingLevel.Market, market), at)?.Range);
    }

    /// <summary>The same settings with other values, to see the effect of a change before it is saved.</summary>
    public PlatformSettings With(TimedTable<TimedValue> values, TimedTable<TimedState> states, TimedTable<TimedPolicy>? policies = null) => new()
    {
        Version = Version, Markets = Markets, Definitions = Definitions, Values = values, SetValues = SetValues, CompanySets = CompanySets,
        Features = Features, Lists = Lists, Items = Items, ItemStates = states, Policies = policies ?? Policies,
    };
}

/// <summary>What the store of the company says about it.</summary>
public sealed class CompanySettings
{
    public static readonly CompanySettings Empty = new();

    public long Version { get; init; }

    /// <summary>Company, legal entity and branch. The values of records are read when they are asked for.</summary>
    public TimedTable<TimedValue> Values { get; init; } = new([]);

    public ILookup<string, ItemFacts> Items { get; init; } = PlatformSettings.NoItems;

    public TimedTable<TimedState> ItemStates { get; init; } = new([]);

    public CompanySettings With(TimedTable<TimedValue> values, TimedTable<TimedState> states) =>
        new() { Version = Version, Values = values, Items = Items, ItemStates = states };
}

/// <summary>The company that is asked about. Without a number it is the platform itself, which has no market.</summary>
public sealed record CompanyFacts(int? TenantId, string? MarketCode)
{
    public static readonly CompanyFacts Platform = new(null, null);

    public string ScopeId => TenantId?.ToString(CultureInfo.InvariantCulture) ?? "";
}
