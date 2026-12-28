using Erp.Configuration.Catalogue.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Data;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Erp.Configuration.Resolution.Data;

/// <summary>A value at one level from one time. The same columns in both stores (C-03).</summary>
public interface ISettingValue : IStartsOn
{
    string Key { get; }

    SettingLevel Level { get; }

    /// <summary>The market code, or the id of the company, the legal entity or the branch. Empty for the platform.</summary>
    string ScopeId { get; }

    /// <summary>JSON. Null only together with <see cref="IsInherit"/>.</summary>
    string? Value { get; }

    /// <summary>«ارجع للموروث»: the level has no value from this time.</summary>
    bool IsInherit { get; }

    /// <summary>The levels under it only read.</summary>
    bool IsLocked { get; }

    /// <summary>The admin kept a value outside a newer range.</summary>
    bool IsRangeException { get; }
}

public sealed class PlatformSettingValue : Row, ISettingValue
{
    public RecordId Id { get; init; }
    public required string Key { get; init; }
    public SettingLevel Level { get; init; }
    public required string ScopeId { get; init; }
    public string? Value { get; init; }
    public bool IsInherit { get; init; }
    public bool IsLocked { get; init; }
    public bool IsRangeException { get; init; }
    public DateTime EffectiveFrom { get; init; }
    public DateTime? CancelledAt { get; set; }
    public RecordId ChangeId { get; init; }
}

public sealed class SettingValue : CompanyRow, ISettingValue
{
    public RecordId Id { get; init; }
    public required string Key { get; init; }
    public SettingLevel Level { get; init; }
    public required string ScopeId { get; init; }
    public string? Value { get; init; }
    public bool IsInherit { get; init; }
    public bool IsLocked { get; init; }
    public bool IsRangeException { get; init; }
    public DateTime EffectiveFrom { get; init; }
    public DateTime? CancelledAt { get; set; }
    public RecordId ChangeId { get; init; }
}

/// <summary>The value of one record, such as a product. A lock above it wins. It is read for a page of records at once.</summary>
public sealed class RecordSettingValue : CompanyRow, IStartsOn
{
    public RecordId Id { get; init; }
    public required string Key { get; init; }
    public required string RecordType { get; init; }
    public RecordId RecordId { get; init; }
    public string? Value { get; init; }
    public bool IsInherit { get; init; }
    public DateTime EffectiveFrom { get; init; }
    public DateTime? CancelledAt { get; set; }
    public RecordId ChangeId { get; init; }
}

internal static class ValueShapes
{
    public static void ApplyPlatform(ModelBuilder model) => model.Entity<PlatformSettingValue>(e =>
    {
        e.ToTable("SettingValue", t => Rules(t, "'Platform', 'Market'")).HasKey(x => x.Id);
        Columns(e);
        e.HasIndex(x => new { x.Key, x.Level, x.ScopeId, x.EffectiveFrom, x.Id });
        e.HasOne<SettingDefinition>().WithMany().HasForeignKey(x => x.Key);
    });

    public static void ApplyCompany(ModelBuilder model)
    {
        model.Entity<SettingValue>(e =>
        {
            e.ToTable("SettingValue", t => Rules(t, "'Company', 'LegalEntity', 'Branch'")).HasKey(x => new { x.TenantId, x.Id });
            Columns(e);
            e.HasIndex(x => new { x.TenantId, x.Key, x.Level, x.ScopeId, x.EffectiveFrom, x.Id });
        });
        model.Entity<RecordSettingValue>(e =>
        {
            e.ToTable("RecordSettingValue", t =>
            {
                t.NotCancelledAfterStart("RecordSettingValue");
                t.HasCheckConstraint("CK_RecordSettingValue_Value", ValueOrInherit);
            }).HasKey(x => new { x.TenantId, x.Id });
            e.Property(x => x.Key).HasMaxLength(CatalogueShape.KeyLength).IsUnicode(false);
            e.Property(x => x.RecordType).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
            e.Property(x => x.Value).HasMaxLength(-1);
            e.HasIndex(x => new { x.TenantId, x.Key, x.RecordType, x.RecordId, x.EffectiveFrom, x.Id });
        });
    }

    private const string ValueOrInherit = "([IsInherit] = 1 and [Value] is null) or ([IsInherit] = 0 and [Value] is not null and isjson([Value], value) = 1)";

    private static void Rules<T>(TableBuilder<T> table, string levels) where T : class, ISettingValue
    {
        table.NotCancelledAfterStart("SettingValue");
        table.HasCheckConstraint("CK_SettingValue_Value", ValueOrInherit);
        table.HasCheckConstraint("CK_SettingValue_Lock", "[IsInherit] = 0 or [IsLocked] = 0");
        table.HasCheckConstraint("CK_SettingValue_Level", $"[Level] in ({levels})");
    }

    private static void Columns<T>(EntityTypeBuilder<T> e) where T : class, ISettingValue
    {
        e.Property(x => x.Key).HasMaxLength(CatalogueShape.KeyLength).IsUnicode(false);
        e.Property(x => x.ScopeId).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
        // Not the json type of the server: that one takes objects and lists only, and most values are one number or one word.
        e.Property(x => x.Value).HasMaxLength(-1);
    }
}
