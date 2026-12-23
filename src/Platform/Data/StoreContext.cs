using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Erp.Platform.Data;

/// <summary>What the base needs to save a change. One for each scope and store.</summary>
public sealed record StoreServices(StoreSession Session, CallContext Call, IClock Clock, Func<IChangeRecorder> Recorder);

/// <summary>
/// The base of every EF context. A save stamps the rows, writes the audit lines and saves, all in one transaction.
/// If an audit line fails, the change fails (T-13).
/// </summary>
public abstract class StoreContext : DbContext
{
    private readonly StoreServices? _services;

    protected StoreContext(DbContextOptions options, StoreServices? services)
        : base(options)
    {
        _services = services;
        services?.Session.Join(this);
    }

    /// <summary>The schema of the module's tables.</summary>
    protected abstract string Schema { get; }

    /// <summary>False only for the audit log itself and for events.</summary>
    protected virtual bool RecordsChanges => true;

    protected StoreServices Services => _services ?? throw new InvalidOperationException("This context was made to build migrations only.");

    public StoreSession Session => Services.Session;

    protected sealed override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        TableConventions.ConfigureTypes(configurationBuilder);

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.HasDefaultSchema(Schema);
        Shape(modelBuilder);
        TableConventions.Apply(modelBuilder, this);
    }

    /// <summary>The module describes its tables here.</summary>
    protected abstract void Shape(ModelBuilder model);

    public sealed override int SaveChanges(bool acceptAllChangesOnSuccess) =>
        throw new NotSupportedException("Use SaveChangesAsync.");

    public sealed override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        var changed = ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToList();
        if (changed.Count == 0)
        {
            return 0;
        }

        // A person with read-only access saves nothing. Lines of the audit log and sessions still work.
        if (Services.Call.ReadOnly && RecordsChanges && this is CompanyContext)
        {
            throw new DomainException(ErrorCode.NotAllowed);
        }

        var rows = 0;
        await Session.InTransactionAsync(
            async ct =>
            {
                Stamp(changed);
                CheckChanges(changed);
                if (RecordsChanges)
                {
                    await Services.Recorder().RecordAsync(this, changed, ct);
                }

                try
                {
                    rows = await base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
                }
                catch (DbUpdateConcurrencyException e)
                {
                    throw await SavedByOtherAsync(e, ct);
                }
            },
            cancellationToken);
        return rows;
    }

    /// <summary>For a rule that holds for every change of a table, such as "a published version never changes".</summary>
    protected virtual void CheckChanges(IReadOnlyList<EntityEntry> changes)
    {
    }

    private void Stamp(List<EntityEntry> changed)
    {
        var now = Services.Clock.UtcNow;
        var by = Services.Call.Person?.UserId;
        foreach (var entry in changed)
        {
            if (entry.Entity is CompanyRow or CompanyLogRow)
            {
                StampCompany(entry);
            }

            if (entry.Entity is Row row)
            {
                if (entry.State == EntityState.Added)
                {
                    row.CreatedAt = now;
                    row.CreatedBy = by;
                }

                row.ChangedAt = now;
                row.ChangedBy = by;
            }
            else if (entry.State != EntityState.Added && entry.Entity is CompanyLogRow)
            {
                throw new InvalidOperationException($"{entry.Metadata.ClrType.Name} is written once and never changed.");
            }
        }
    }

    private void StampCompany(EntityEntry entry)
    {
        var tenant = ((CompanyContext)this).TenantId;
        var column = entry.Property(nameof(ICompanyRow.TenantId));
        if (entry.State == EntityState.Added)
        {
            column.CurrentValue = tenant;
        }
        else if (!Equals(column.OriginalValue, tenant) || !Equals(column.CurrentValue, tenant))
        {
            throw new InvalidOperationException("A row of another company is in this change.");
        }
    }

    /// <summary>Rule 6: the second save is refused, with the name and the time of the first.</summary>
    private static async Task<DomainException> SavedByOtherAsync(DbUpdateConcurrencyException e, CancellationToken ct)
    {
        var saved = await e.Entries[0].GetDatabaseValuesAsync(ct);
        if (saved is null)
        {
            return new DomainException(ErrorCode.NotFound);
        }

        return e.Entries[0].Entity is Row
            ? new DomainException(ErrorCode.ChangedByOther)
            {
                ChangedAt = saved.GetValue<DateTime>(nameof(Row.ChangedAt)),
                ChangedByUserId = saved.GetValue<RecordId?>(nameof(Row.ChangedBy))?.Value,
            }
            : new DomainException(ErrorCode.ChangedByOther);
    }
}

/// <summary>Tables in the platform store.</summary>
public abstract class PlatformContext(DbContextOptions options, StoreServices? services) : StoreContext(options, services);

/// <summary>Tables in the company store. Every row and every query belongs to the company of the call.</summary>
public abstract class CompanyContext(DbContextOptions options, StoreServices? services) : StoreContext(options, services)
{
    /// <summary>Read by the company filter on every query.</summary>
    public int TenantId => Services.Call.Company.TenantId;
}
