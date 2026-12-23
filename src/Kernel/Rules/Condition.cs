using System.Globalization;
using System.Text.Json.Serialization;
using Erp.Kernel.Values;

namespace Erp.Kernel.Rules;

/// <summary>
/// A condition built in the screen and stored as JSON (T-17): field, comparison, value; and / or.
/// There are no scripts. The same tree gives the answer and a sentence that a person can read.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(CompareCondition), "compare")]
[JsonDerivedType(typeof(AllCondition), "all")]
[JsonDerivedType(typeof(AnyCondition), "any")]
public abstract record Condition
{
    /// <summary>Deep enough for a person to read. It also stops a hostile tree.</summary>
    public const int MaxDepth = 5;

    public abstract bool Holds(IRuleFacts facts);

    /// <summary>Every field that the rule reads, to check it when it is saved.</summary>
    public abstract IEnumerable<string> Fields();

    public abstract Text2 Say(IRuleWords words);

    internal abstract int Depth { get; }

    public void Check(IReadOnlySet<string> knownFields)
    {
        ArgumentNullException.ThrowIfNull(knownFields);
        if (Depth > MaxDepth)
        {
            throw new RuleException($"A condition can be {MaxDepth} levels deep at most.");
        }

        if (Fields().FirstOrDefault(f => !knownFields.Contains(f)) is { } unknown)
        {
            throw new RuleException($"The field «{unknown}» is not known here.");
        }
    }
}

[JsonConverter(typeof(JsonStringEnumConverter<Comparison>))]
public enum Comparison
{
    [JsonStringEnumMemberName("eq")] Equal,
    [JsonStringEnumMemberName("ne")] NotEqual,
    [JsonStringEnumMemberName("gt")] More,
    [JsonStringEnumMemberName("gte")] MoreOrEqual,
    [JsonStringEnumMemberName("lt")] Less,
    [JsonStringEnumMemberName("lte")] LessOrEqual,
    [JsonStringEnumMemberName("in")] OneOf,
    [JsonStringEnumMemberName("empty")] Empty,
    [JsonStringEnumMemberName("filled")] Filled,
}

/// <summary>Values are text in the JSON. They are read by the type of the field.</summary>
public sealed record CompareCondition(string Field, Comparison Is, IReadOnlyList<string>? Values = null) : Condition
{
    internal override int Depth => 1;

    public override IEnumerable<string> Fields() => [Field];

    public override bool Holds(IRuleFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var actual = facts.Read(Field);
        var isEmpty = actual is null or "" || (actual is IReadOnlyCollection<string> list && list.Count == 0);
        return Is switch
        {
            Comparison.Empty => isEmpty,
            Comparison.Filled => !isEmpty,
            Comparison.Equal => !isEmpty && Matches(actual!, One()),
            Comparison.NotEqual => isEmpty || !Matches(actual!, One()),
            Comparison.OneOf => !isEmpty && (Values ?? []).Any(v => Matches(actual!, v)),
            // An empty value is not more or less than anything.
            Comparison.More => !isEmpty && Order(actual!, One()) > 0,
            Comparison.MoreOrEqual => !isEmpty && Order(actual!, One()) >= 0,
            Comparison.Less => !isEmpty && Order(actual!, One()) < 0,
            Comparison.LessOrEqual => !isEmpty && Order(actual!, One()) <= 0,
            _ => throw new RuleException("Unknown comparison."),
        };
    }

    public override Text2 Say(IRuleWords words)
    {
        ArgumentNullException.ThrowIfNull(words);
        var name = words.FieldName(Field);
        var values = (Values ?? []).Select(v => words.ValueName(Field, v)).ToList();
        var ar = string.Join("، ", values.Select(v => v.Ar));
        var en = string.Join(", ", values.Select(v => v.En));
        return Is switch
        {
            Comparison.Equal => new($"{name.Ar} = {ar}", $"{name.En} is {en}"),
            Comparison.NotEqual => new($"{name.Ar} مش {ar}", $"{name.En} is not {en}"),
            Comparison.More => new($"{name.Ar} أكتر من {ar}", $"{name.En} is more than {en}"),
            Comparison.MoreOrEqual => new($"{name.Ar} {ar} أو أكتر", $"{name.En} is {en} or more"),
            Comparison.Less => new($"{name.Ar} أقل من {ar}", $"{name.En} is less than {en}"),
            Comparison.LessOrEqual => new($"{name.Ar} {ar} أو أقل", $"{name.En} is {en} or less"),
            Comparison.OneOf => new($"{name.Ar} واحد من: {ar}", $"{name.En} is one of: {en}"),
            Comparison.Empty => new($"{name.Ar} فاضي", $"{name.En} is empty"),
            Comparison.Filled => new($"{name.Ar} مكتوب", $"{name.En} is filled"),
            _ => throw new RuleException("Unknown comparison."),
        };
    }

    private string One() => Values is [var only]
        ? only
        : throw new RuleException($"The comparison on «{Field}» needs one value.");

    private bool Matches(object actual, string expected) => actual switch
    {
        string text => string.Equals(text, expected, StringComparison.OrdinalIgnoreCase),
        bool flag => bool.TryParse(expected, out var b) ? flag == b : throw NotComparable(expected),
        IReadOnlyCollection<string> list => list.Contains(expected, StringComparer.OrdinalIgnoreCase),
        _ => Order(actual, expected) == 0,
    };

    private int Order(object actual, string expected) => actual switch
    {
        decimal number when decimal.TryParse(expected, NumberStyles.Number, CultureInfo.InvariantCulture, out var n) => number.CompareTo(n),
        DateOnly date when DateOnly.TryParseExact(expected, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) => date.CompareTo(d),
        _ => throw NotComparable(expected),
    };

    private RuleException NotComparable(string expected) => new($"«{Field}» cannot be compared with «{expected}».");
}

public sealed record AllCondition(IReadOnlyList<Condition> Of) : Condition
{
    internal override int Depth => 1 + Of.Select(c => c.Depth).DefaultIfEmpty().Max();

    public override IEnumerable<string> Fields() => Of.SelectMany(c => c.Fields());

    /// <summary>With nothing inside, it always holds: «في كل الأحوال».</summary>
    public override bool Holds(IRuleFacts facts) => Of.All(c => c.Holds(facts));

    public override Text2 Say(IRuleWords words) => Of.Count == 0
        ? new Text2("في كل الأحوال", "Always")
        : Sentence.Join(Of, words, " و", " and ");
}

public sealed record AnyCondition(IReadOnlyList<Condition> Of) : Condition
{
    internal override int Depth => 1 + Of.Select(c => c.Depth).DefaultIfEmpty().Max();

    public override IEnumerable<string> Fields() => Of.SelectMany(c => c.Fields());

    public override bool Holds(IRuleFacts facts) => Of.Any(c => c.Holds(facts));

    public override Text2 Say(IRuleWords words) => Of.Count == 0
        ? new Text2("ولا مرة", "Never")
        : Sentence.Join(Of, words, " أو ", " or ");
}

internal static class Sentence
{
    public static Text2 Join(IReadOnlyList<Condition> parts, IRuleWords words, string ar, string en)
    {
        var said = parts.Select(p => (Text: p.Say(words), Group: p is AllCondition or AnyCondition && parts.Count > 1)).ToList();
        return new Text2(
            string.Join(ar, said.Select(s => s.Group ? $"({s.Text.Ar})" : s.Text.Ar)),
            string.Join(en, said.Select(s => s.Group ? $"({s.Text.En})" : s.Text.En)));
    }
}
