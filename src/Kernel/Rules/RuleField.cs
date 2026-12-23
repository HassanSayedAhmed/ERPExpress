using Erp.Kernel.Values;

namespace Erp.Kernel.Rules;

/// <summary>What a condition or a formula reads. A value is a decimal, a string, a bool, a DateOnly, a list of strings, or null.</summary>
public interface IRuleFacts
{
    object? Read(string field);
}

public sealed class RuleFacts(IReadOnlyDictionary<string, object?> values) : IRuleFacts
{
    public object? Read(string field) => values.TryGetValue(field, out var value)
        ? value
        : throw new RuleException($"The field «{field}» is not known here.");
}

/// <summary>Gives the readable name of a field or of an option, for the sentence.</summary>
public interface IRuleWords
{
    Text2 FieldName(string field);

    Text2 ValueName(string field, string value);
}

/// <summary>The rule itself is wrong: an unknown field, or two values that cannot be compared.</summary>
public sealed class RuleException(string message) : Exception(message);
