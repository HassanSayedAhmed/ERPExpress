using Erp.Kernel.Ids;

namespace Erp.Tenancy.Contracts;

public enum GrantKind
{
    Implementer,
    Support,
}

/// <summary>A way into a company that is not the person's own, for a limited time (T-11).</summary>
public sealed record GrantInfo(RecordId Id, int TenantId, GrantKind Kind, bool ReadOnly, DateTime EndsAt);

public interface IAccessGrants
{
    /// <summary>Only the grants that are valid at this moment. One that waits for the owner is not, and an implementer who was stopped has none.</summary>
    Task<IReadOnlyList<GrantInfo>> ValidAsync(RecordId userId, CancellationToken ct = default);

    /// <summary>True for an active implementer. Such a person needs a second factor (T-10).</summary>
    Task<bool> IsImplementerAsync(RecordId userId, CancellationToken ct = default);
}
