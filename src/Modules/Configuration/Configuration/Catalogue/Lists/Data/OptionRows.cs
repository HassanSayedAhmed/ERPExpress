using Erp.Configuration.Catalogue.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Erp.Configuration.Catalogue.Lists.Data;

/// <summary>A list whose items the admin can change. Its key is also a setting.</summary>
public sealed class OptionList : Row
{
    public required string Key { get; init; }

    /// <summary>A JSON list of <see cref="FieldItem"/>: how an item behaves, and which fields it needs (C-07).</summary>
    public required string ItemSchema { get; set; }

    public bool MustHaveActive { get; set; }
    public bool AllowsAdding { get; set; }
}

/// <summary>One item, in the store of the level that added it. It is never deleted: old records point to it.</summary>
public interface IOptionItem
{
    RecordId Id { get; }
    string ListKey { get; }
    SettingLevel Level { get; }
    string ScopeId { get; }
    string Code { get; }
    string NameAr { get; }
    string NameEn { get; }
    string Fields { get; }
    bool IsBuiltIn { get; }
    RecordId CreatedByChangeId { get; }
}

public sealed class PlatformOptionItem : Row, IOptionItem
{
    /// <summary>Unique across databases, so a record of any company can point to it.</summary>
    public RecordId Id { get; init; }

    public required string ListKey { get; init; }
    public SettingLevel Level { get; init; }
    public required string ScopeId { get; init; }
    public required string Code { get; init; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public required string Fields { get; set; }
    public bool IsBuiltIn { get; init; }
    public RecordId CreatedByChangeId { get; init; }
}

public sealed class OptionItem : CompanyRow, IOptionItem
{
    public RecordId Id { get; init; }
    public required string ListKey { get; init; }
    public SettingLevel Level { get; init; }
    public required string ScopeId { get; init; }
    public required string Code { get; init; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public required string Fields { get; set; }
    public bool IsBuiltIn { get; init; }
    public RecordId CreatedByChangeId { get; init; }
}

/// <summary>What one level says about an item. An empty field leaves what the levels above it say.</summary>
public interface IOptionState : IStartsOn
{
    RecordId ItemId { get; }
    SettingLevel Level { get; }
    string ScopeId { get; }
    OptionStatus? State { get; }
    int? SortOrder { get; }
    string? NameAr { get; }
    string? NameEn { get; }
    bool IsLocked { get; }
}

public sealed class PlatformOptionState : Row, IOptionState
{
    public RecordId Id { get; init; }
    public RecordId ItemId { get; init; }
    public SettingLevel Level { get; init; }
    public required string ScopeId { get; init; }
    public OptionStatus? State { get; init; }
    public int? SortOrder { get; init; }
    public string? NameAr { get; init; }
    public string? NameEn { get; init; }
    public bool IsLocked { get; init; }
    public DateTime EffectiveFrom { get; init; }
    public DateTime? CancelledAt { get; set; }
    public RecordId ChangeId { get; init; }
}

public sealed class OptionState : CompanyRow, IOptionState
{
    public RecordId Id { get; init; }
    public RecordId ItemId { get; init; }
    public SettingLevel Level { get; init; }
    public required string ScopeId { get; init; }
    public OptionStatus? State { get; init; }
    public int? SortOrder { get; init; }
    public string? NameAr { get; init; }
    public string? NameEn { get; init; }
    public bool IsLocked { get; init; }
    public DateTime EffectiveFrom { get; init; }
    public DateTime? CancelledAt { get; set; }
    public RecordId ChangeId { get; init; }
}

internal static class OptionShape
{
    public static void ApplyPlatform(ModelBuilder model)
    {
        model.Entity<OptionList>(e =>
        {
            e.ToTable("OptionList").HasKey(x => x.Key);
            e.Property(x => x.Key).HasMaxLength(CatalogueShape.KeyLength).IsUnicode(false);
            e.Property(x => x.ItemSchema).HasColumnType("json");
            e.HasOne<SettingDefinition>().WithOne().HasForeignKey<OptionList>(x => x.Key);
        });
        model.Entity<PlatformOptionItem>(e =>
        {
            e.ToTable("OptionItem").HasKey(x => x.Id);
            Item(e);
            e.HasIndex(x => new { x.ListKey, x.Level, x.ScopeId, x.Code }).IsUnique();
            e.HasOne<OptionList>().WithMany().HasForeignKey(x => x.ListKey);
        });
        model.Entity<PlatformOptionState>(e =>
        {
            e.ToTable("OptionState", State).HasKey(x => x.Id);
            e.Property(x => x.ScopeId).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
            e.HasIndex(x => new { x.ItemId, x.Level, x.ScopeId, x.EffectiveFrom, x.Id });
            e.HasOne<PlatformOptionItem>().WithMany().HasForeignKey(x => x.ItemId);
        });
    }

    public static void ApplyCompany(ModelBuilder model)
    {
        model.Entity<OptionItem>(e =>
        {
            e.ToTable("OptionItem").HasKey(x => new { x.TenantId, x.Id });
            Item(e);
            e.HasIndex(x => new { x.TenantId, x.ListKey, x.Level, x.ScopeId, x.Code }).IsUnique();
        });
        model.Entity<OptionState>(e =>
        {
            // No link to the item: it can be one of the platform store.
            e.ToTable("OptionState", State).HasKey(x => new { x.TenantId, x.Id });
            e.Property(x => x.ScopeId).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
            e.HasIndex(x => new { x.TenantId, x.ItemId, x.Level, x.ScopeId, x.EffectiveFrom, x.Id });
        });
    }

    private static void State<T>(TableBuilder<T> table) where T : class, IOptionState => table.NotCancelledAfterStart("OptionState");

    private static void Item<T>(EntityTypeBuilder<T> e) where T : class, IOptionItem
    {
        e.Property(x => x.ListKey).HasMaxLength(CatalogueShape.KeyLength).IsUnicode(false);
        e.Property(x => x.ScopeId).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
        e.Property(x => x.Code).HasMaxLength(CatalogueShape.KeyLength).IsUnicode(false);
        e.Property(x => x.Fields).HasColumnType("json");
    }
}
