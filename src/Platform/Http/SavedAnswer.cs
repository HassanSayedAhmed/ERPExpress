using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Data;

namespace Erp.Platform.Http;

/// <summary>
/// On a text of an answer that <see cref="Idempotency.OnlyOnce"/> saves: it is a code or a number of a document,
/// and never something about a person.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NotPersonalAttribute : Attribute;

/// <summary>
/// A saved answer stays for days outside the marked fields, so it holds only ids, amounts, times and codes (T-14).
/// What this check does not know, it refuses: a new field cannot bring personal data here by mistake.
/// </summary>
public static class SavedAnswer
{
    private static readonly HashSet<Type> Plain =
        [typeof(decimal), typeof(Guid), typeof(DateTime), typeof(DateTimeOffset), typeof(DateOnly), typeof(TimeOnly), typeof(TimeSpan), typeof(RecordId), typeof(Money)];

    private static readonly ConcurrentDictionary<Type, string?> Known = new();

    /// <summary>The first field that must not be saved, or nothing.</summary>
    public static string? FirstRefused(Type answer)
    {
        ArgumentNullException.ThrowIfNull(answer);
        return Known.GetOrAdd(answer, static type => Find(type, type.Name, []));
    }

    private static string? Find(Type type, string path, HashSet<Type> seen)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;
        if ((type.IsPrimitive && type != typeof(char)) || type.IsEnum || Plain.Contains(type) || !seen.Add(type))
        {
            return null;
        }

        if (type == typeof(string) || type == typeof(char) || type == typeof(object) || type.IsAssignableTo(typeof(IDictionary)))
        {
            // The same type can be safe in one field and not in another.
            seen.Remove(type);
            return path;
        }

        if (type.IsAssignableTo(typeof(IEnumerable)))
        {
            var item = type.IsArray
                ? type.GetElementType()
                : type.GetInterfaces().Append(type).FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>))?.GetGenericArguments()[0];
            return item is null ? path : Find(item, path, seen);
        }

        var fields = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        // A type without fields that we can see, such as JsonElement, can hold anything.
        return fields.Length == 0 || type.Namespace?.StartsWith("System", StringComparison.Ordinal) == true
            ? path
            : fields.Select(f => Check(f, $"{path}.{f.Name}", seen)).FirstOrDefault(found => found is not null);
    }

    private static string? Check(PropertyInfo field, string path, HashSet<Type> seen)
    {
        if (field.IsDefined(typeof(PersonalAttribute)) || field.IsDefined(typeof(SecretAttribute)))
        {
            return path;
        }

        return field.IsDefined(typeof(NotPersonalAttribute)) ? null : Find(field.PropertyType, path, seen);
    }
}
