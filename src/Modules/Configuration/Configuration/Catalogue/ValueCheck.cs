using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Values;

namespace Erp.Configuration.Catalogue;

/// <param name="IsRange">The value has the right form and is outside what is allowed. Else the form is wrong.</param>
/// <param name="Message">For the person who typed it.</param>
public sealed record ValueFault(bool IsRange, Text2 Message);

/// <summary>Checks a value against the form and the range of its setting. The same for a default, a value and a set.</summary>
public static class ValueCheck
{
    private static readonly Text2 NotSwitch = new("لازم تكون شغال أو مقفول", "It is on or off");
    private static readonly Text2 NotNumber = new("لازم يكون رقم", "It must be a number");
    private static readonly Text2 NotText = new("لازم يكون نص", "It must be a text");
    private static readonly Text2 NotAmount = new("لازم يكون مبلغ وعملته", "It must be an amount with its currency");
    private static readonly Text2 NotKnown = new("الاختيار ده مش موجود", "This choice does not exist");
    private static readonly Text2 NotList = new("لازم تكون قايمة اختيارات من غير تكرار", "It must be a list of choices, each one once");
    private static readonly Text2 NotComplete = new("في بيانات ناقصة أو زيادة", "Something is missing, or is too much");
    private static readonly Text2 Empty = new("لازم تكتب قيمة", "Write a value");
    private static readonly Text2 NoUnlimited = new("«من غير حد» مش مسموحة هنا", "“No limit” is not allowed here");

    public static ValueFault? Find(SettingKind kind, ValueShape shape, ValueRange range, JsonElement value)
    {
        ArgumentNullException.ThrowIfNull(shape);
        ArgumentNullException.ThrowIfNull(range);
        return kind switch
        {
            SettingKind.Switch => value.ValueKind is JsonValueKind.True or JsonValueKind.False ? null : Wrong(NotSwitch),
            SettingKind.Number => Number(value, range),
            SettingKind.Limit => IsUnlimited(value) ? (range.AllowUnlimited ? null : new ValueFault(true, NoUnlimited)) : Number(value, range),
            SettingKind.Amount => Amount(value, range),
            SettingKind.Choice => Choice(value, [.. shape.Choices.Select(c => c.Value)], range),
            SettingKind.MultiChoice => Choices(value, shape, range),
            SettingKind.Text or SettingKind.Definition => Text(value, shape.MayBeEmpty, range),
            SettingKind.ObjectValue or SettingKind.Schedule => Object(value, shape.Fields),
            // The items of a list are changed one by one, and never as one value (C-06).
            _ => Wrong(NotComplete),
        };
    }

    /// <summary>The values of the fields of an item. A needed field may still be empty: then the item cannot be turned on (FR-062).</summary>
    public static ValueFault? FindInFields(JsonElement fields, IReadOnlyList<FieldItem> shape) => Object(fields, shape, mayMiss: true);

    private static ValueFault? Number(JsonElement value, ValueRange range) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? InRange(number, range) : Wrong(NotNumber);

    private static ValueFault? Amount(JsonElement value, ValueRange range)
    {
        try
        {
            return InRange(SettingJson.Read<Money>(value).Amount, range);
        }
        catch (JsonException)
        {
            return Wrong(NotAmount);
        }
    }

    private static ValueFault? InRange(decimal number, ValueRange range)
    {
        if (number < range.Min)
        {
            return new ValueFault(true, new($"أقل قيمة {range.Min:0.####}", $"The lowest is {range.Min:0.####}"));
        }

        if (number > range.Max)
        {
            return new ValueFault(true, new($"أعلى قيمة {range.Max:0.####}", $"The highest is {range.Max:0.####}"));
        }

        return range.Step is { } step && (number - (range.Min ?? 0)) % step != 0
            ? new ValueFault(true, new($"القيمة بتزيد {step:0.####} كل مرة", $"It goes in steps of {step:0.####}"))
            : null;
    }

    private static ValueFault? Choice(JsonElement value, IReadOnlyList<string> choices, ValueRange range) =>
        value.ValueKind != JsonValueKind.String || !choices.Contains(value.GetString()!) ? Wrong(NotKnown)
        : range.Choices?.Contains(value.GetString()!) == false ? new ValueFault(true, NotKnown)
        : null;

    private static ValueFault? Choices(JsonElement value, ValueShape shape, ValueRange range)
    {
        if (value.ValueKind != JsonValueKind.Array)
        {
            return Wrong(NotList);
        }

        var items = value.EnumerateArray().ToList();
        if (items.Count == 0)
        {
            return shape.MayBeEmpty ? null : Wrong(Empty);
        }

        string[] choices = [.. shape.Choices.Select(c => c.Value)];
        return items.Select(i => Choice(i, choices, range)).FirstOrDefault(f => f is not null)
            ?? (items.DistinctBy(i => i.GetString()).Count() == items.Count ? null : Wrong(NotList));
    }

    private static ValueFault? Text(JsonElement value, bool mayBeEmpty, ValueRange range)
    {
        if (value.ValueKind != JsonValueKind.String)
        {
            return Wrong(NotText);
        }

        var text = value.GetString()!;
        return string.IsNullOrWhiteSpace(text) ? (mayBeEmpty ? null : Wrong(Empty)) : InRange(text.Length, range with { Step = null });
    }

    private static ValueFault? Object(JsonElement value, IReadOnlyList<FieldItem> fields, bool mayMiss = false)
    {
        if (value.ValueKind != JsonValueKind.Object || value.EnumerateObject().Any(p => fields.All(f => f.Name != p.Name)))
        {
            return Wrong(NotComplete);
        }

        foreach (var field in fields)
        {
            if (!value.TryGetProperty(field.Name, out var part) || part.ValueKind == JsonValueKind.Null)
            {
                if (field.Needed && !mayMiss)
                {
                    return Wrong(NotComplete);
                }

                continue;
            }

            var fault = field.Type switch
            {
                FieldType.Switch => part.ValueKind is JsonValueKind.True or JsonValueKind.False ? null : Wrong(NotSwitch),
                FieldType.Limit when IsUnlimited(part) => null,
                FieldType.Number or FieldType.Limit => Number(part, new ValueRange()),
                FieldType.Amount => Amount(part, new ValueRange()),
                FieldType.Choice => Choice(part, [.. field.Choices.Select(c => c.Value)], new ValueRange()),
                _ => Text(part, mayMiss || !field.Needed, new ValueRange()),
            };
            if (fault is not null)
            {
                return fault with { Message = new($"{field.NameAr}: {fault.Message.Ar}", $"{field.NameEn}: {fault.Message.En}") };
            }
        }

        return null;
    }

    private static bool IsUnlimited(JsonElement value) => value.ValueKind == JsonValueKind.String && value.ValueEquals(Limit.UnlimitedText);

    private static ValueFault Wrong(Text2 message) => new(false, message);
}
