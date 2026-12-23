using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Erp.Customization.Items;

public enum ItemState
{
    Active,
    Archived,
}

[Audited("config_item", Label = nameof(Key))]
public sealed class ConfigItem : CompanyRow
{
    public RecordId Id { get; init; }
    public required string Type { get; init; }
    public required string Key { get; init; }
    public ItemState State { get; set; }

    /// <summary>Empty until the first publish.</summary>
    public RecordId? CurrentVersionId { get; set; }
}

public enum VersionState
{
    Draft,
    Published,
}

[Audited("config_item_version")]
public sealed class ConfigItemVersion : CompanyRow
{
    public RecordId Id { get; init; }
    public RecordId ItemId { get; init; }
    public int VersionNo { get; init; }
    public VersionState State { get; set; }
    public required string Body { get; set; }
    public required string BodyHash { get; set; }
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? PublishedAt { get; set; }
    public RecordId? Author { get; set; }
    public string? Reason { get; set; }

    /// <summary>The package that brought it from the sandbox.</summary>
    public RecordId? PackageId { get; set; }
}

public sealed class CustomizationContext(DbContextOptions<CustomizationContext> options, StoreServices? services) : CompanyContext(options, services)
{
    public DbSet<ConfigItem> Items => Set<ConfigItem>();
    public DbSet<ConfigItemVersion> Versions => Set<ConfigItemVersion>();

    protected override string Schema => "cfg";

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Entity<ConfigItem>(e =>
        {
            e.ToTable("ConfigItem").HasKey(x => new { x.TenantId, x.Id });
            e.Property(x => x.Type).HasMaxLength(40).IsUnicode(false);
            e.Property(x => x.Key).HasMaxLength(100).IsUnicode(false);
            e.HasIndex(x => new { x.TenantId, x.Type, x.Key }).IsUnique();
        });
        model.Entity<ConfigItemVersion>(e =>
        {
            e.ToTable("ConfigItemVersion", t => t.HasCheckConstraint(
                "CK_ConfigItemVersion_Published", "[State] = 'Draft' or ([PublishedAt] is not null and [EffectiveFrom] is not null)"))
                .HasKey(x => new { x.TenantId, x.Id });
            e.Property(x => x.Body).HasColumnType("json");
            e.Property(x => x.BodyHash).HasMaxLength(64).IsUnicode(false);
            e.Property(x => x.Reason).HasMaxLength(1000);
            e.HasIndex(x => new { x.TenantId, x.ItemId, x.VersionNo }).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.ItemId }).IsUnique().HasFilter("[State] = 'Draft'").HasDatabaseName("UX_ConfigItemVersion_OneDraft");
            e.HasOne<ConfigItem>().WithMany().HasForeignKey(x => new { x.TenantId, x.ItemId });
        });
    }

    /// <summary>A published version never changes: old records point to it.</summary>
    protected override void CheckChanges(IReadOnlyList<EntityEntry> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        if (changes.Any(c => c.Entity is ConfigItemVersion && c.State != EntityState.Added
            && c.Property(nameof(ConfigItemVersion.State)).OriginalValue is VersionState.Published))
        {
            throw new InvalidOperationException("A published version never changes. Make a new one.");
        }
    }
}

public sealed class CustomizationContextFactory : MigrationFactory<CustomizationContext>;
