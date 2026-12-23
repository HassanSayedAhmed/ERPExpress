using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Erp.Kernel.Ids;

/// <summary>
/// The id of a record (T-06): 41 bits of time, 10 bits of server number, 12 bits of counter.
/// It grows with time, so new rows go to the end of a table, and it is unique across databases.
/// JSON carries it as text, because JavaScript loses digits above 53 bits.
/// It is never a secret.
/// </summary>
[JsonConverter(typeof(RecordIdJsonConverter))]
public readonly record struct RecordId(long Value) : IComparable<RecordId>, IParsable<RecordId>
{
    public static RecordId None => default;

    public bool IsNone => Value == 0;

    public int CompareTo(RecordId other) => Value.CompareTo(other.Value);

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);

    public static RecordId Parse(string s, IFormatProvider? provider = null) =>
        TryParse(s, provider, out var id) ? id : throw new FormatException("Not a record id.");

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out RecordId result)
    {
        var ok = long.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value > 0;
        result = ok ? new RecordId(value) : None;
        return ok;
    }

    public static bool operator <(RecordId a, RecordId b) => a.Value < b.Value;
    public static bool operator >(RecordId a, RecordId b) => a.Value > b.Value;
    public static bool operator <=(RecordId a, RecordId b) => a.Value <= b.Value;
    public static bool operator >=(RecordId a, RecordId b) => a.Value >= b.Value;
}

public sealed class RecordIdJsonConverter : JsonConverter<RecordId>
{
    public override RecordId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String && RecordId.TryParse(reader.GetString(), null, out var id)
            ? id
            : throw new JsonException("An id must be text that holds a number.");

    public override void Write(Utf8JsonWriter writer, RecordId value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value.ToString());
    }
}
