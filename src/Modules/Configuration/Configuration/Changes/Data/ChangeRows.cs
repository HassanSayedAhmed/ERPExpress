using Erp.Configuration.Catalogue.Data;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Erp.Configuration.Changes.Data;

public enum ChangeActor
{
    Admin,
    Implementer,
    Account,

    /// <summary>A release or a job.</summary>
    System,
}

public enum ChangeState
{
    PendingApproval,
    Scheduled,
    Applied,
    Rejected,
    Cancelled,
    Failed,
}

/// <summary>
/// The record of one change (FR-052): who, why, from when, and the old and new value of each item. Its items start together.
/// It is in the store of its values, so both are saved or none.
/// </summary>
public interface ISettingChange
{
    RecordId Id { get; }
    RecordId? BatchId { get; }
    RecordId? ActorId { get; }
    ChangeActor ActorKind { get; }
    string Reason { get; }
    DateTime EffectiveFrom { get; }

    /// <summary>A JSON list of <see cref="ChangedItem"/>.</summary>
    string Items { get; }

    /// <summary>The effect that the person saw before the save.</summary>
    string? Effect { get; }

    ChangeState State { get; set; }
    RecordId? ApprovalRequestId { get; }

    /// <summary>Never the actor (FR-054).</summary>
    RecordId? ApprovedBy { get; }

    RecordId? RestoresChangeId { get; }
    DateOnly? RestoresDate { get; }
    DateTime CreatedAt { get; }
}

[Audited("setting_change")]
public sealed class PlatformSettingChange : Row, ISettingChange
{
    public RecordId Id { get; init; }
    public RecordId? BatchId { get; init; }

    /// <summary>For a change about one company that is kept in the platform store, such as its contract.</summary>
    public int? TenantId { get; init; }

    public RecordId? ActorId { get; init; }
    public ChangeActor ActorKind { get; init; }
    public required string Reason { get; init; }
    public DateTime EffectiveFrom { get; set; }
    public required string Items { get; init; }
    public string? Effect { get; init; }
    public ChangeState State { get; set; }
    public RecordId? ApprovalRequestId { get; set; }
    public RecordId? ApprovedBy { get; set; }
    public RecordId? RestoresChangeId { get; init; }
    public DateOnly? RestoresDate { get; init; }
}

[Audited("setting_change")]
public sealed class SettingChange : CompanyRow, ISettingChange
{
    public RecordId Id { get; init; }
    public RecordId? BatchId { get; init; }
    public RecordId? ActorId { get; init; }
    public ChangeActor ActorKind { get; init; }
    public required string Reason { get; init; }
    public DateTime EffectiveFrom { get; set; }
    public required string Items { get; init; }
    public string? Effect { get; init; }
    public ChangeState State { get; set; }
    public RecordId? ApprovalRequestId { get; set; }
    public RecordId? ApprovedBy { get; set; }
    public RecordId? RestoresChangeId { get; init; }
    public DateOnly? RestoresDate { get; init; }
}

/// <summary>One change for many companies (FR-055). It has a line for each of them, and goes on after a stop.</summary>
public sealed class ChangeBatch : Row
{
    public RecordId Id { get; init; }
    public RecordId? ActorId { get; init; }
    public required string Reason { get; init; }
    public DateTime EffectiveFrom { get; init; }
    public required string Items { get; init; }
}

public enum BatchLineState
{
    Waiting,
    Done,

    /// <summary>With the reason. Nothing of it was saved for this company.</summary>
    Failed,
}

public sealed class ChangeBatchLine : Row
{
    public RecordId BatchId { get; init; }
    public int TenantId { get; init; }
    public BatchLineState State { get; set; }

    /// <summary>The code of the refusal.</summary>
    public string? Failure { get; set; }
}

/// <summary>Grows by one in the transaction of each change (C-08). One row for the platform, and one for each company.</summary>
public interface IVersionRow
{
    long Version { get; set; }
}

public sealed class PlatformConfigVersion : Row, IVersionRow
{
    public const string OnlyScope = "platform";

    public required string Scope { get; init; }
    public long Version { get; set; }
}

public sealed class CompanyConfigVersion : CompanyRow, IVersionRow
{
    public const string OnlyScope = "company";

    public required string Scope { get; init; }
    public long Version { get; set; }
}

internal static class ChangeShape
{
    private const int ReasonLength = 1000;

    /// <summary>What a finished change may still get.</summary>
    private static readonly HashSet<string> Free =
        [nameof(ISettingChange.State), nameof(ISettingChange.EffectiveFrom), nameof(ISettingChange.ApprovalRequestId), nameof(ISettingChange.ApprovedBy), "ChangedAt", "ChangedBy", "RowVersion"];

    public static void ApplyPlatform(ModelBuilder model)
    {
        model.Entity<PlatformSettingChange>(e =>
        {
            e.ToTable("SettingChange", Approver).HasKey(x => x.Id);
            Change(e);
            e.HasIndex(x => new { x.TenantId, x.Id });
            e.HasIndex(x => new { x.State, x.EffectiveFrom });
            e.HasOne<ChangeBatch>().WithMany().HasForeignKey(x => x.BatchId);
        });
        model.Entity<ChangeBatch>(e =>
        {
            e.ToTable("ChangeBatch").HasKey(x => x.Id);
            e.Property(x => x.Reason).HasMaxLength(ReasonLength);
            e.Property(x => x.Items).HasColumnType("json");
        });
        model.Entity<ChangeBatchLine>(e =>
        {
            // The key lets a line run only once.
            e.ToTable("ChangeBatchLine").HasKey(x => new { x.BatchId, x.TenantId });
            e.Property(x => x.Failure).HasMaxLength(100).IsUnicode(false);
            e.HasOne<ChangeBatch>().WithMany().HasForeignKey(x => x.BatchId);
        });
        model.Entity<PlatformConfigVersion>(e =>
        {
            e.ToTable("ConfigVersion").HasKey(x => x.Scope);
            e.Property(x => x.Scope).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
        });
    }

    public static void ApplyCompany(ModelBuilder model)
    {
        model.Entity<SettingChange>(e =>
        {
            e.ToTable("SettingChange", Approver).HasKey(x => new { x.TenantId, x.Id });
            Change(e);
            e.HasIndex(x => new { x.TenantId, x.State, x.EffectiveFrom });
        });
        model.Entity<CompanyConfigVersion>(e =>
        {
            e.ToTable("ConfigVersion").HasKey(x => new { x.TenantId, x.Scope });
            e.Property(x => x.Scope).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
        });
    }

    /// <summary>What was changed, why and by whom stays as it was.</summary>
    public static void Check(IReadOnlyList<EntityEntry> changes)
    {
        if (changes.Any(c => c.Entity is ISettingChange
            && (c.State == EntityState.Deleted || (c.State == EntityState.Modified && c.Properties.Any(p => p.IsModified && !Free.Contains(p.Metadata.Name))))))
        {
            throw new InvalidOperationException("The record of a change is never edited. Only its state moves on.");
        }
    }

    private static void Approver<T>(TableBuilder<T> table) where T : class, ISettingChange =>
        table.HasCheckConstraint("CK_SettingChange_Approver", "[ApprovedBy] is null or [ActorId] is null or [ApprovedBy] <> [ActorId]");

    private static void Change<T>(EntityTypeBuilder<T> e) where T : class, ISettingChange
    {
        e.Property(x => x.Reason).HasMaxLength(ReasonLength);
        e.Property(x => x.Items).HasColumnType("json");
        e.Property(x => x.Effect).HasColumnType("json");
    }
}
