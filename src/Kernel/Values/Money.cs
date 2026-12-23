using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Erp.Kernel.Values;

/// <summary>An amount always with its currency, 4 decimals, never a floating number (data-model rule 5).</summary>
[JsonConverter(typeof(MoneyJsonConverter))]
public readonly record struct Money
{
    public const int Decimals = 4;

    public Money(decimal amount, string currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        if (currency.Length != 3 || !currency.All(char.IsAsciiLetterUpper))
        {
            throw new ArgumentException("A currency is three capital letters, such as EGP.", nameof(currency));
        }

        if (decimal.Round(amount, Decimals) != amount)
        {
            throw new ArgumentException("An amount has 4 decimals at most. Round it first.", nameof(amount));
        }

        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; }

    public string Currency { get; }

    public static Money Zero(string currency) => new(0, currency);

    /// <summary>For the result of a multiplication or a division, where extra decimals are expected.</summary>
    public static Money Rounded(decimal amount, string currency) =>
        new(decimal.Round(amount, Decimals, MidpointRounding.AwayFromZero), currency);

    public Money Times(decimal factor) => Rounded(Amount * factor, Currency);

    public static Money operator +(Money a, Money b) => new(a.Amount + b.SameAs(a).Amount, a.Currency);
    public static Money operator -(Money a, Money b) => new(a.Amount - b.SameAs(a).Amount, a.Currency);
    public static Money operator -(Money a) => new(-a.Amount, a.Currency);
    public static bool operator <(Money a, Money b) => a.Amount < b.SameAs(a).Amount;
    public static bool operator >(Money a, Money b) => a.Amount > b.SameAs(a).Amount;
    public static bool operator <=(Money a, Money b) => a.Amount <= b.SameAs(a).Amount;
    public static bool operator >=(Money a, Money b) => a.Amount >= b.SameAs(a).Amount;

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Amount:0.00##} {Currency}");

    private Money SameAs(Money other) => Currency == other.Currency
        ? this
        : throw new InvalidOperationException($"Cannot mix {other.Currency} with {Currency}. Convert first.");
}

/// <summary>{ "amount": "749.00", "currency": "EGP" }, with the amount as text.</summary>
public sealed class MoneyJsonConverter : JsonConverter<Money>
{
    public override Money Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var json = JsonDocument.ParseValue(ref reader);
        var root = json.RootElement;
        if (root.ValueKind == JsonValueKind.Object
            && root.TryGetProperty("amount", out var amount) && amount.ValueKind == JsonValueKind.String
            && root.TryGetProperty("currency", out var currency) && currency.ValueKind == JsonValueKind.String
            && decimal.TryParse(amount.GetString(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
        {
            try
            {
                return new Money(value, currency.GetString()!);
            }
            catch (ArgumentException e)
            {
                throw new JsonException(e.Message, e);
            }
        }

        throw new JsonException("Money needs an amount as text and a currency.");
    }

    public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStartObject();
        writer.WriteString("amount", value.Amount.ToString("0.00##", CultureInfo.InvariantCulture));
        writer.WriteString("currency", value.Currency);
        writer.WriteEndObject();
    }
}
