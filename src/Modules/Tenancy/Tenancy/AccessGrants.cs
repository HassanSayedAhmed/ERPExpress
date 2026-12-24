using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Tenancy.Contracts;
using Erp.Tenancy.Data;
using Erp.Tenancy.Data.Access;
using Microsoft.EntityFrameworkCore;

namespace Erp.Tenancy;

public sealed class AccessGrants(TenancyContext db, IClock clock) : IAccessGrants
{
    public async Task<IReadOnlyList<GrantInfo>> ValidAsync(RecordId userId, CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        return await db.Grants.AsNoTracking()
            .Where(g => g.UserId == userId && g.State == GrantState.Active && g.StartsAt <= now && g.EndsAt > now)
            .Where(g => g.Kind != GrantKind.Implementer || db.Implementers.Any(i => i.UserId == userId && i.State == ImplementerState.Active))
            .Join(db.Tenants, g => g.TenantId, t => t.Id, (g, t) => new { g, t })
            // The platform's own company is for its members only (T-12). A sandbox grant never opens production.
            .Where(x => x.t.Kind == TenantKind.Client
                && (x.g.Area == GrantArea.Sandbox) == (x.t.Environment == TenantEnvironment.Sandbox))
            // The grant that allows more comes first.
            .OrderBy(x => x.g.ReadOnly).ThenByDescending(x => x.g.EndsAt)
            .Select(x => new GrantInfo(x.g.Id, x.g.TenantId, x.g.Kind, x.g.ReadOnly, x.g.EndsAt))
            .ToListAsync(ct);
    }

    public Task<bool> IsImplementerAsync(RecordId userId, CancellationToken ct = default) =>
        db.Implementers.AnyAsync(i => i.UserId == userId && i.State == ImplementerState.Active, ct);
}
