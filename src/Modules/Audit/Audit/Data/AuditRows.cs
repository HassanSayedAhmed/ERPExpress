using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Erp.Audit.Data;

/// <summary>The columns of one audit line, the same in both stores (data-model "Audit").</summary>
public interface IAuditLine
{
    RecordId Id { get; }
    DateTime At { get; }
    RecordId? ActorId { get; }
    ActorKind ActorKind { get; }
    RecordId? OnBehalfOf { get; }
    RecordId? AccessGrantId { get; }
    string Action { get; }
    string RecordKind { get; }
    RecordId? RecordId { get; }
    string? RecordLabel { get; }
    string? Changes { get; }
    string? Reason { get; }
    string? Ip { get; }
    string RequestId { get; }
}

public sealed record AuditLine(
    RecordId Id, DateTime At, RecordId? ActorId, ActorKind ActorKind, RecordId? AccessGrantId, string Action, string RecordKind,
    RecordId? RecordId, string? RecordLabel, string? Changes, string? Reason, string? Ip, string RequestId,
    RecordId? LegalEntityId, RecordId? BranchId);

public sealed class AuditEntry : CompanyLogRow, IAuditLine, IScopedRow, IWrittenOnce
{
    public RecordId Id { get; init; }
    public DateTime At { get; init; }
    public RecordId? ActorId { get; init; }
    public ActorKind ActorKind { get; init; }
    public RecordId? OnBehalfOf { get; init; }
    public RecordId? AccessGrantId { get; init; }
    public string Action { get; init; } = "";
    public string RecordKind { get; init; } = "";
    public RecordId? RecordId { get; init; }
    public string? RecordLabel { get; init; }
    public string? Changes { get; init; }
    public string? Reason { get; init; }
    public string? Ip { get; init; }
    public string RequestId { get; init; } = "";
    public RecordId? LegalEntityId { get; init; }
    public RecordId? BranchId { get; init; }
}

/// <summary>For actions that belong to no single company.</summary>
public sealed class PlatformAuditEntry : IAuditLine, IWrittenOnce
{
    public RecordId Id { get; init; }
    public DateTime At { get; init; }
    public RecordId? ActorId { get; init; }
    public ActorKind ActorKind { get; init; }
    public RecordId? OnBehalfOf { get; init; }
    public RecordId? AccessGrantId { get; init; }
    public string Action { get; init; } = "";
    public string RecordKind { get; init; } = "";
    public RecordId? RecordId { get; init; }
    public string? RecordLabel { get; init; }
    public string? Changes { get; init; }
    public string? Reason { get; init; }
    public string? Ip { get; init; }
    public string RequestId { get; init; } = "";
}

/// <summary>
/// Old and new values of a personal field 🔒. It has the record's own permission and is deleted with the record's
/// personal data. The audit line stays, and then shows «البيانات اتمسحت».
/// </summary>
public sealed class RecordHistory : CompanyLogRow, INeverChanged
{
    public RecordId Id { get; init; }
    public string RecordKind { get; init; } = "";
    public RecordId RecordId { get; init; }
    public RecordId AuditEntryId { get; init; }
    public string Field { get; init; } = "";
    [Personal] public string? OldValue { get; init; }
    [Personal] public string? NewValue { get; init; }
}

public sealed class PlatformRecordHistory : INeverChanged
{
    public RecordId Id { get; init; }
    public string RecordKind { get; init; } = "";
    public RecordId RecordId { get; init; }
    public RecordId AuditEntryId { get; init; }
    public string Field { get; init; } = "";
    [Personal] public string? OldValue { get; init; }
    [Personal] public string? NewValue { get; init; }
}

/// <summary>The proof of one finished day: how many lines it had, and a hash of them that also covers the day before.</summary>
public sealed class AuditSeal : CompanyLogRow, IWrittenOnce
{
    public DateOnly Day { get; init; }
    public int Lines { get; init; }
    public string Hash { get; init; } = "";
    public DateTime CopiedAt { get; init; }
}

public sealed class PlatformAuditSeal : IWrittenOnce
{
    public DateOnly Day { get; init; }
    public int Lines { get; init; }
    public string Hash { get; init; } = "";
    public DateTime CopiedAt { get; init; }
}

public sealed class AuditContext(DbContextOptions<AuditContext> options, StoreServices? services) : CompanyContext(options, services)
{
    public DbSet<AuditEntry> Entries => Set<AuditEntry>();
    public DbSet<RecordHistory> History => Set<RecordHistory>();
    public DbSet<AuditSeal> Seals => Set<AuditSeal>();

    protected override string Schema => "aud";

    protected override bool RecordsChanges => false;

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Entity<AuditEntry>(e =>
        {
            e.ToTable("AuditEntry").HasKey(x => new { x.TenantId, x.Id });
            AuditShape.Line(e);
            e.HasIndex(x => new { x.TenantId, x.RecordKind, x.RecordId, x.Id });
            e.HasIndex(x => new { x.TenantId, x.At });
        });
        model.Entity<RecordHistory>(e =>
        {
            e.ToTable("RecordHistory").HasKey(x => new { x.TenantId, x.Id });
            AuditShape.History(e);
            e.HasIndex(x => new { x.TenantId, x.RecordKind, x.RecordId });
        });
        model.Entity<AuditSeal>(e =>
        {
            e.ToTable("AuditSeal").HasKey(x => new { x.TenantId, x.Day });
            e.Property(x => x.Hash).HasMaxLength(64).IsUnicode(false);
        });
    }
}

public sealed class PlatformAuditContext(DbContextOptions<PlatformAuditContext> options, StoreServices? services) : PlatformContext(options, services)
{
    public DbSet<PlatformAuditEntry> Entries => Set<PlatformAuditEntry>();
    public DbSet<PlatformRecordHistory> History => Set<PlatformRecordHistory>();
    public DbSet<PlatformAuditSeal> Seals => Set<PlatformAuditSeal>();

    protected override string Schema => "aud";

    protected override bool RecordsChanges => false;

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Entity<PlatformAuditEntry>(e =>
        {
            e.ToTable("AuditEntry").HasKey(x => x.Id);
            AuditShape.Line(e);
            e.HasIndex(x => new { x.RecordKind, x.RecordId, x.Id });
            e.HasIndex(x => x.At);
        });
        model.Entity<PlatformRecordHistory>(e =>
        {
            e.ToTable("RecordHistory").HasKey(x => x.Id);
            AuditShape.History(e);
            e.HasIndex(x => new { x.RecordKind, x.RecordId });
        });
        model.Entity<PlatformAuditSeal>(e =>
        {
            e.ToTable("AuditSeal").HasKey(x => x.Day);
            e.Property(x => x.Hash).HasMaxLength(64).IsUnicode(false);
        });
    }
}

internal static class AuditShape
{
    public static void Line<T>(EntityTypeBuilder<T> e) where T : class, IAuditLine
    {
        e.Property(x => x.Action).HasMaxLength(60).IsUnicode(false);
        e.Property(x => x.RecordKind).HasMaxLength(60).IsUnicode(false);
        e.Property(x => x.RecordLabel).HasMaxLength(120);
        e.Property(x => x.Changes).HasColumnType("json");
        e.Property(x => x.Reason).HasMaxLength(1000);
        e.Property(x => x.Ip).HasMaxLength(45).IsUnicode(false);
        e.Property(x => x.RequestId).HasMaxLength(100).IsUnicode(false);
    }

    public static void History<T>(EntityTypeBuilder<T> e) where T : class
    {
        e.Property("RecordKind").HasMaxLength(60).IsUnicode(false);
        e.Property("Field").HasMaxLength(100);
        e.Property("OldValue").HasMaxLength(-1);
        e.Property("NewValue").HasMaxLength(-1);
    }
}

public sealed class AuditContextFactory : MigrationFactory<AuditContext>;

public sealed class PlatformAuditContextFactory : MigrationFactory<PlatformAuditContext>;
