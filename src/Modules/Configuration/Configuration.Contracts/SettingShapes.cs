using System.Text.Json;
using System.Text.Json.Serialization;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Configuration.Contracts;

/// <summary>Where a value is set, from general to specific (settings-resolution §1). The numbers are the order.</summary>
public enum SettingLevel
{
    Default = 0,
    Platform = 1,
    Market = 2,
    BusinessType = 3,

    /// <summary>The contract profile «التعاقد».</summary>
    Profile = 4,

    Company = 5,

    /// <summary>Only for keys that say so: tax, invoices and numbering.</summary>
    LegalEntity = 6,

    Branch = 7,
    Record = 8,
}

public enum SettingKind
{
    Switch,
    Limit,
    Number,
    Amount,
    Choice,
    MultiChoice,
    List,
    Text,
    Schedule,

    /// <summary>A few values that are inherited, locked and changed as one.</summary>
    [JsonStringEnumMemberName("object")]
    ObjectValue,

    /// <summary>The key of an item that an editor of 002 makes, such as a workflow.</summary>
    Definition,
}

/// <summary>
/// A setting as the code asks for it. A module keeps its keys in static fields, and the build fails if a key is not in a
/// manifest (C-16). The code never holds a default.
/// </summary>
public sealed record SettingKey<T>(string Key)
{
    public override string ToString() => Key;
}

/// <summary>One record that can have its own value, such as a product.</summary>
public sealed record SettingRecord(string Kind, RecordId Id);

/// <summary>The place that a value is asked for. Without a company it is the platform itself.</summary>
public sealed record SettingPlace
{
    public static readonly SettingPlace Platform = new();

    public int? TenantId { get; init; }

    public RecordId? LegalEntityId { get; init; }

    public RecordId? BranchId { get; init; }

    public SettingRecord? Record { get; init; }

    public static SettingPlace Of(int tenantId) => new() { TenantId = tenantId };
}

/// <summary>A number, or «من غير حد». «من غير حد» is a real value: an empty value means "inherit" (C-02).</summary>
[JsonConverter(typeof(LimitJsonConverter))]
public readonly record struct Limit(decimal? Most)
{
    public const string UnlimitedText = "unlimited";

    public static readonly Limit Unlimited = new(null);

    public bool IsUnlimited => Most is null;

    /// <summary>True when this many are allowed.</summary>
    public bool Allows(decimal count) => Most is not { } most || count <= most;
}

public sealed class LimitJsonConverter : JsonConverter<Limit>
{
    public override Limit Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.TokenType switch
    {
        JsonTokenType.Number => new Limit(reader.GetDecimal()),
        JsonTokenType.String when reader.ValueTextEquals(Limit.UnlimitedText) => Limit.Unlimited,
        _ => throw new JsonException($"A limit is a number or «{Limit.UnlimitedText}»."),
    };

    public override void Write(Utf8JsonWriter writer, Limit value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        if (value.Most is { } most)
        {
            writer.WriteNumberValue(most);
        }
        else
        {
            writer.WriteStringValue(Limit.UnlimitedText);
        }
    }
}

/// <summary>A value with where it comes from.</summary>
/// <param name="Value">The value in force.</param>
/// <param name="Source">The level that it comes from: «جاية من».</param>
/// <param name="ChangeId">Who set it and why. Null for the default.</param>
/// <param name="LockedBy">The level that stops the lower ones, if any.</param>
public sealed record ValueInForce<T>(T Value, SettingLevel Source, RecordId? ChangeId, SettingLevel? LockedBy);

/// <summary>A value that starts later. <paramref name="Value"/> is null when the level goes back to the inherited value.</summary>
public sealed record PlannedValue(JsonElement? Value, DateTime From, RecordId ChangeId);

/// <param name="Level">The level.</param>
/// <param name="ScopeId">Which market, company or branch.</param>
/// <param name="Value">Null when this level has no value of its own.</param>
/// <param name="IsLocked">The levels under it only read.</param>
/// <param name="InForce">False for a saved value that a lock above it stops, or that a lower level replaces.</param>
/// <param name="ChangeId">Who set it and why.</param>
/// <param name="Planned">What starts later, the nearest first.</param>
public sealed record LevelValue(
    SettingLevel Level, string? ScopeId, JsonElement? Value, bool IsLocked, bool InForce, RecordId? ChangeId, IReadOnlyList<PlannedValue> Planned)
{
    /// <summary>The admin kept this value outside a newer range.</summary>
    public bool IsRangeException { get; init; }
}

/// <summary>The answer of <see cref="ISettings.ExplainAsync"/>: the value in force, and every level that the key allows here (FR-022).</summary>
public sealed record SettingExplained(string Key, ValueInForce<JsonElement> InForce, IReadOnlyList<LevelValue> Levels);

public enum OptionStatus
{
    Off,
    On,
    Archived,
}

/// <summary>
/// One item of a list, as one place sees it. Code reads <paramref name="Fields"/>, and never compares a name or a code (C-07).
/// </summary>
/// <param name="Id">Records point to it. It is the same in every database.</param>
/// <param name="Code">For people and for imports.</param>
/// <param name="Name">As this place names it.</param>
/// <param name="Status">On, off or archived.</param>
/// <param name="From">The level that added the item.</param>
/// <param name="Fields">How the item behaves: a JSON object.</param>
/// <param name="Missing">Needed fields that are still empty. The item cannot be turned on (FR-062).</param>
public sealed record Option(
    RecordId Id, string Code, Text2 Name, OptionStatus Status, SettingLevel From, JsonElement Fields, IReadOnlyList<string> Missing);

/// <summary>How a value is written and read. The same for the manifest, the store and the API.</summary>
public static class SettingJson
{
    public static JsonSerializerOptions Options { get; } = Make();

    public static T Read<T>(JsonElement value) => value.Deserialize<T>(Options)
        ?? throw new JsonException("A setting never has an empty value.");

    public static JsonElement Write<T>(T value) => JsonSerializer.SerializeToElement(value, Options);

    private static JsonSerializerOptions Make()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            // A small slip in a manifest is a fault, not a value that nobody reads.
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            NumberHandling = JsonNumberHandling.Strict,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower, allowIntegerValues: false));
        options.MakeReadOnly(populateMissingResolver: true);
        return options;
    }
}
