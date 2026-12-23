using System.Reflection;
using Erp.Kernel.Ids;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Erp.Platform.Data;

/// <summary>A row that someone made and may change. The base fills all of these.</summary>
public abstract class Row
{
    public DateTime CreatedAt { get; internal set; }
    public RecordId? CreatedBy { get; internal set; }
    public DateTime ChangedAt { get; internal set; }
    public RecordId? ChangedBy { get; internal set; }
    public byte[] RowVersion { get; internal set; } = [];
}

/// <summary>A row of the company store. It is behind both walls between companies (T-05).</summary>
public interface ICompanyRow
{
    int TenantId { get; }
}

/// <summary>A row of the company store that can change.</summary>
public abstract class CompanyRow : Row, ICompanyRow
{
    /// <summary>The base sets it from the call. No code writes it.</summary>
    public int TenantId { get; internal set; }
}

/// <summary>A row that is written once: audit lines and events. It has no "changed" columns.</summary>
public abstract class CompanyLogRow : ICompanyRow
{
    public int TenantId { get; internal set; }
}

/// <summary>A business record: it also belongs to a legal entity and a branch (FR-001).</summary>
public interface IScopedRow
{
    RecordId? LegalEntityId { get; }
    RecordId? BranchId { get; }
}

/// <summary>An order or a document keeps the time of the settings it started with (C-09).</summary>
public interface IHasConfigTime
{
    DateTime ConfigAt { get; }
}

/// <summary>A record that is open to custom fields (T-16). Never null: an empty object.</summary>
public interface IHasCustomFields
{
    string Custom { get; }
}

/// <summary>
/// A personal field 🔒 (T-14). Its value never goes to the audit log, events, search or app logs.
/// The audit line keeps only its name and a reference to the record's own history.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PersonalAttribute : Attribute;

/// <summary>A secret, such as a password hash. The audit log says only that it changed, and no history is kept.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SecretAttribute : Attribute;

/// <summary>Changes that nobody needs in the audit log, such as "last seen".</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NotAuditedAttribute : Attribute;

/// <summary>A record whose changes are logged by the base (module-services §2).</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class AuditedAttribute(string recordKind) : Attribute
{
    public string RecordKind { get; } = recordKind;

    /// <summary>The property used as a label in the log: a number or a code, never a person's name.</summary>
    public string? Label { get; init; }
}

/// <summary>Reads the marks above from the model.</summary>
public static class FieldMarks
{
    public static bool IsPersonal(this IReadOnlyPropertyBase property) => Has<PersonalAttribute>(property);

    public static bool IsSecret(this IReadOnlyPropertyBase property) => Has<SecretAttribute>(property);

    public static bool IsNotAudited(this IReadOnlyPropertyBase property) => Has<NotAuditedAttribute>(property);

    private static bool Has<T>(IReadOnlyPropertyBase property) where T : Attribute => property?.PropertyInfo?.GetCustomAttribute<T>() is not null;
}
