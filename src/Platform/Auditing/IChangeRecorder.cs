using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Erp.Platform.Auditing;

/// <summary>The save hook of the audit log. The Audit module supplies it. No setting turns it off.</summary>
public interface IChangeRecorder
{
    /// <summary>Writes the lines for these changes in the same transaction, before the change itself.</summary>
    Task RecordAsync(StoreContext context, IReadOnlyList<EntityEntry> changes, CancellationToken ct);
}

public enum AuditStore
{
    Company,
    Platform,
}

/// <summary>What the base cannot see (module-services §2): post, export, view of personal data, sign-in. There is no free text.</summary>
public interface IAuditLog
{
    Task LogAsync(AuditStore store, string action, string recordKind, RecordId? recordId, string? label = null, string? reason = null, CancellationToken ct = default);
}
