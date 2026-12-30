using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Values;

namespace Erp.Configuration.Catalogue;

/// <summary>A range that is inside another one (FR-040), and the nearest value that is allowed.</summary>
public static class ValueRanges
{
    /// <summary>What both of them allow. The step is the one of the setting.</summary>
    public static ValueRange Both(ValueRange above, ValueRange? here)
    {
        ArgumentNullException.ThrowIfNull(above);
        return here is null ? above : new ValueRange
        {
            Min = above.Min is { } min && !(here.Min > min) ? min : here.Min,
            Max = above.Max is { } max && !(here.Max < max) ? max : here.Max,
            Step = above.Step,
            AllowUnlimited = above.AllowUnlimited && here.AllowUnlimited,
            Choices = above.Choices is null ? here.Choices : here.Choices is null ? above.Choices : [.. above.Choices.Intersect(here.Choices)],
        };
    }

    /// <summary>What is wrong with a narrower range, or null.</summary>
    public static Text2? Fault(Definition definition, ValueRange range)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(range);
        switch (definition.Kind)
        {
            case SettingKind.Number or SettingKind.Limit or SettingKind.Amount:
                if (range.Choices is not null || range.Step is not null || (range.Min is null && range.Max is null && range.AllowUnlimited == definition.Range.AllowUnlimited))
                {
                    return new("اكتب أقل قيمة أو أعلى قيمة", "Write the lowest or the highest value");
                }

                if (range.Min > range.Max)
                {
                    return new("أقل قيمة لازم تكون أصغر من أعلى قيمة", "The lowest value must be less than the highest one");
                }

                if (range.AllowUnlimited && !definition.Range.AllowUnlimited)
                {
                    return new("«من غير حد» مش مسموحة هنا", "“No limit” is not allowed here");
                }

                return new[] { range.Min, range.Max }.OfType<decimal>()
                    .Select(end => ValueCheck.Find(SettingKind.Number, definition.Shape, definition.Range, SettingJson.Write(end))?.Message).FirstOrDefault(m => m is not null);

            case SettingKind.Choice or SettingKind.MultiChoice:
                return range is { Min: null, Max: null, Step: null, AllowUnlimited: false, Choices: { Count: > 0 } choices }
                    && choices.All(c => definition.Shape.Choices.Any(s => s.Value == c) && definition.Range.Choices?.Contains(c) != false)
                    ? null
                    : new("اختار على الأقل اختيار واحد من الموجودين", "Choose at least one of the choices");

            default:
                return new("الإعداد ده مالوش حدود", "This setting has no range");
        }
    }

    /// <summary>Null when no value is near, as for a choice or for «من غير حد» without a highest number.</summary>
    public static JsonElement? Nearest(SettingKind kind, ValueRange range, JsonElement value)
    {
        ArgumentNullException.ThrowIfNull(range);
        decimal? Clamp(decimal number) => number < range.Min ? range.Min : number > range.Max ? range.Max : null;
        switch (kind)
        {
            case SettingKind.Limit when value.ValueKind == JsonValueKind.String:
                return range.Max is { } most ? SettingJson.Write(most) : null;
            case SettingKind.Number or SettingKind.Limit:
                return Clamp(value.GetDecimal()) is { } near ? SettingJson.Write(near) : null;
            case SettingKind.Amount:
                var money = SettingJson.Read<Money>(value);
                return Clamp(money.Amount) is { } amount ? SettingJson.Write(new Money(amount, money.Currency)) : null;
            default:
                return null;
        }
    }
}
