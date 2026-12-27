using System.Text.Json;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.Platform.Http;
using Microsoft.EntityFrameworkCore;

namespace Erp.Platform.Events;

/// <summary>Something that happened, saved with the change itself (T-08). It holds ids, amounts and codes, never a person's data.</summary>
public sealed class BusinessEvent : CompanyLogRow, IScopedRow, IHasConfigTime, IWrittenOnce
{
    public RecordId Id { get; init; }
    public string Type { get; init; } = "";
    public int Version { get; init; }
    public string RecordKind { get; init; } = "";
    public RecordId RecordId { get; init; }
    public DateTime At { get; init; }
    public RecordId? ActorId { get; init; }
    public RecordId? LegalEntityId { get; init; }
    public RecordId? BranchId { get; init; }
    public RecordId? StorefrontId { get; init; }
    public bool IsMoney { get; init; }
    public string Data { get; init; } = "{}";
    public DateTime ConfigAt { get; init; }

    public static BusinessEvent From(NewEvent happened, EventType type, RecordId id, RecordId? actorId, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(happened);
        ArgumentNullException.ThrowIfNull(type);
        return new BusinessEvent
        {
            Id = id,
            Type = type.Name,
            Version = type.Version,
            RecordKind = happened.RecordKind,
            RecordId = happened.RecordId,
            At = now,
            ActorId = actorId,
            LegalEntityId = happened.LegalEntityId,
            BranchId = happened.BranchId,
            StorefrontId = happened.StorefrontId,
            IsMoney = type.IsMoney,
            Data = JsonSerializer.Serialize(happened.Data, type.Data, JsonSerializerOptions.Web),
            ConfigAt = happened.ConfigAt ?? now,
        };
    }
}

public enum DeliveryState
{
    Waiting,
    Done,

    /// <summary>It failed too many times. Later events of the same record wait behind it until a person looks.</summary>
    Failed,
}

public sealed class EventDelivery : CompanyRow
{
    public RecordId EventId { get; init; }
    public string Listener { get; init; } = "";
    public string RecordKind { get; init; } = "";
    public RecordId RecordId { get; init; }
    public DeliveryState State { get; set; }
    public int Tries { get; set; }
    public DateTime NextTryAt { get; set; }
    public string? Error { get; set; }
}

public sealed class EventContext(DbContextOptions<EventContext> options, StoreServices? services) : CompanyContext(options, services)
{
    public DbSet<BusinessEvent> Events => Set<BusinessEvent>();

    public DbSet<EventDelivery> Deliveries => Set<EventDelivery>();

    /// <summary>Answers of calls that must not run twice. Here because they share the transaction of every module.</summary>
    public DbSet<IdempotentCall> Calls => Set<IdempotentCall>();

    protected override string Schema => "evt";

    protected override bool RecordsChanges => false;

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Entity<BusinessEvent>(e =>
        {
            e.ToTable("BusinessEvent").HasKey(x => new { x.TenantId, x.Id });
            e.Property(x => x.Type).HasMaxLength(100).IsUnicode(false);
            e.Property(x => x.RecordKind).HasMaxLength(60).IsUnicode(false);
            e.Property(x => x.Data).HasColumnType("json");
            e.HasIndex(x => new { x.TenantId, x.Type, x.Id });
            e.HasIndex(x => new { x.TenantId, x.RecordKind, x.RecordId, x.Id });
        });
        model.Entity<EventDelivery>(e =>
        {
            e.ToTable("EventDelivery").HasKey(x => new { x.TenantId, x.EventId, x.Listener });
            e.Property(x => x.Listener).HasMaxLength(100).IsUnicode(false);
            e.Property(x => x.RecordKind).HasMaxLength(60).IsUnicode(false);
            e.Property(x => x.Error).HasMaxLength(1000);
            e.HasOne<BusinessEvent>().WithMany().HasForeignKey(x => new { x.TenantId, x.EventId });
            // Only the open ones are ever searched.
            e.HasIndex(x => new { x.TenantId, x.Listener, x.RecordKind, x.RecordId, x.EventId }).HasFilter("[State] <> 'Done'");
        });
        model.Entity<IdempotentCall>(e =>
        {
            e.ToTable("IdempotentCall").HasKey(x => new { x.TenantId, x.Key });
            e.Property(x => x.Key).HasMaxLength(100).IsUnicode(false);
            e.Property(x => x.RequestHash).HasMaxLength(64).IsUnicode(false);
            e.Property(x => x.Answer).HasMaxLength(-1);
            e.HasIndex(x => new { x.TenantId, x.CreatedAt });
        });
    }
}

public sealed class EventContextFactory : MigrationFactory<EventContext>;
