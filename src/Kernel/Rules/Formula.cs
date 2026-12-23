using System.Globalization;
using System.Text.Json.Serialization;
using Erp.Kernel.Values;

namespace Erp.Kernel.Rules;

/// <summary>
/// A small calculation over number fields of the same record (T-17): + − × ÷, round, minimum and maximum.
/// The answer is null when a field is empty or when it divides by zero, so a screen shows «—» and not a wrong number.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(NumberFormula), "number")]
[JsonDerivedType(typeof(FieldFormula), "field")]
[JsonDerivedType(typeof(MathFormula), "math")]
[JsonDerivedType(typeof(RoundFormula), "round")]
public abstract record Formula
{
    public const int MaxDepth = 8;

    public abstract decimal? Work(IRuleFacts facts);

    public abstract IEnumerable<string> Fields();

    public abstract Text2 Say(IRuleWords words);

    internal abstract int Depth { get; }

    public void Check(IReadOnlySet<string> numberFields)
    {
        ArgumentNullException.ThrowIfNull(numberFields);
        if (Depth > MaxDepth)
        {
            throw new RuleException($"A formula can be {MaxDepth} levels deep at most.");
        }

        if (Fields().FirstOrDefault(f => !numberFields.Contains(f)) is { } unknown)
        {
            throw new RuleException($"«{unknown}» is not a number field of this record.");
        }
    }
}

public sealed record NumberFormula(decimal Value) : Formula
{
    internal override int Depth => 1;
    public override decimal? Work(IRuleFacts facts) => Value;
    public override IEnumerable<string> Fields() => [];

    public override Text2 Say(IRuleWords words)
    {
        var text = Value.ToString("0.####", CultureInfo.InvariantCulture);
        return new Text2(text, text);
    }
}

public sealed record FieldFormula(string Field) : Formula
{
    internal override int Depth => 1;

    public override decimal? Work(IRuleFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return facts.Read(Field) switch
        {
            null => null,
            decimal number => number,
            _ => throw new RuleException($"«{Field}» is not a number."),
        };
    }

    public override IEnumerable<string> Fields() => [Field];

    public override Text2 Say(IRuleWords words)
    {
        ArgumentNullException.ThrowIfNull(words);
        return words.FieldName(Field);
    }
}

[JsonConverter(typeof(JsonStringEnumConverter<MathStep>))]
public enum MathStep
{
    [JsonStringEnumMemberName("add")] Add,
    [JsonStringEnumMemberName("subtract")] Subtract,
    [JsonStringEnumMemberName("multiply")] Multiply,
    [JsonStringEnumMemberName("divide")] Divide,
    [JsonStringEnumMemberName("min")] Smallest,
    [JsonStringEnumMemberName("max")] Largest,
}

public sealed record MathFormula(MathStep Step, Formula Left, Formula Right) : Formula
{
    internal override int Depth => 1 + Math.Max(Left.Depth, Right.Depth);

    public override IEnumerable<string> Fields() => Left.Fields().Concat(Right.Fields());

    public override decimal? Work(IRuleFacts facts)
    {
        if (Left.Work(facts) is not { } a || Right.Work(facts) is not { } b)
        {
            return null;
        }

        try
        {
            return Step switch
            {
                MathStep.Add => a + b,
                MathStep.Subtract => a - b,
                MathStep.Multiply => a * b,
                MathStep.Divide => b == 0 ? null : a / b,
                MathStep.Smallest => Math.Min(a, b),
                MathStep.Largest => Math.Max(a, b),
                _ => throw new RuleException("Unknown step."),
            };
        }
        catch (OverflowException)
        {
            return null;
        }
    }

    public override Text2 Say(IRuleWords words)
    {
        var (a, b) = (Left.Say(words), Right.Say(words));
        return Step switch
        {
            MathStep.Smallest => new($"الأقل من ({a.Ar}، {b.Ar})", $"the smaller of ({a.En}, {b.En})"),
            MathStep.Largest => new($"الأكبر من ({a.Ar}، {b.Ar})", $"the larger of ({a.En}, {b.En})"),
            _ => new($"({a.Ar} {Sign} {b.Ar})", $"({a.En} {Sign} {b.En})"),
        };
    }

    private string Sign => Step switch
    {
        MathStep.Add => "+",
        MathStep.Subtract => "−",
        MathStep.Multiply => "×",
        MathStep.Divide => "÷",
        _ => throw new RuleException("Unknown step."),
    };
}

public sealed record RoundFormula(Formula Of, int Decimals) : Formula
{
    internal override int Depth => 1 + Of.Depth;

    public override IEnumerable<string> Fields() => Of.Fields();

    public override decimal? Work(IRuleFacts facts) => Decimals is < 0 or > Money.Decimals
        ? throw new RuleException($"Round to {Money.Decimals} decimals at most.")
        : Of.Work(facts) is { } value ? decimal.Round(value, Decimals, MidpointRounding.AwayFromZero) : null;

    public override Text2 Say(IRuleWords words)
    {
        var of = Of.Say(words);
        return new($"تقريب {of.Ar} لـ {Decimals} رقم عشري", $"{of.En} rounded to {Decimals} decimals");
    }
}
