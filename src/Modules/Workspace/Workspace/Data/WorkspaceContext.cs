using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Workspace.Data;

/// <summary>
/// The filters, columns and order of one list, kept by a person for themselves or for everyone who sees the list.
/// It is a preference and not a business record, so its owner can delete it.
/// </summary>
[Audited("saved_view", Label = nameof(ListKey))]
public sealed class SavedView : CompanyRow
{
    public RecordId Id { get; init; }
    public required string ListKey { get; init; }

    /// <summary>The user. It stays right when the person's place in the company changes.</summary>
    public RecordId OwnerId { get; init; }

    /// <summary>Free text, so the audit log does not keep it.</summary>
    [NotAudited] public required string Name { get; set; }

    public bool IsShared { get; set; }
    public required string Filters { get; set; }
    public string? Columns { get; set; }
    public string? Sort { get; set; }
}

public sealed class WorkspaceContext(DbContextOptions<WorkspaceContext> options, StoreServices? services) : CompanyContext(options, services)
{
    public const int MaxViewName = 100;

    public DbSet<SavedView> Views => Set<SavedView>();

    protected override string Schema => "ui";

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Entity<SavedView>(e =>
        {
            e.ToTable("SavedView").HasKey(x => new { x.TenantId, x.Id });
            e.Property(x => x.ListKey).HasMaxLength(60).IsUnicode(false);
            e.Property(x => x.Name).HasMaxLength(MaxViewName);
            e.Property(x => x.Filters).HasColumnType("json");
            e.Property(x => x.Columns).HasColumnType("json");
            e.Property(x => x.Sort).HasMaxLength(101).IsUnicode(false);
            e.HasIndex(x => new { x.TenantId, x.ListKey, x.OwnerId, x.Name }).IsUnique();
        });
    }
}

public sealed class WorkspaceContextFactory : MigrationFactory<WorkspaceContext>;
