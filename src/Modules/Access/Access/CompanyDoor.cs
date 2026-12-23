using Erp.Access.Data.Platform;
using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Erp.Tenancy.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Erp.Access;

/// <summary>Who may enter which company, now. It is asked on every call, so an end works at once.</summary>
public sealed class CompanyDoor(PeopleContext db, ICompanyDirectory companies, IAccessGrants grants) : ICompanyDoor, IPersonNames
{
    public async Task<WayIn?> FindAsync(RecordId userId, string companyCode, CancellationToken ct)
    {
        if (await companies.FindAsync(companyCode, ct) is not { } company)
        {
            return null;
        }

        if (await IsMemberAsync(userId, company.Place.TenantId, ct))
        {
            return new WayIn(company.Place, ActorKind.User, null, company.IsClosed);
        }

        var grant = (await grants.ValidAsync(userId, ct)).FirstOrDefault(g => g.TenantId == company.Place.TenantId);
        return grant is null
            ? null
            : new WayIn(company.Place, grant.Kind == GrantKind.Support ? ActorKind.Support : ActorKind.Implementer, grant.Id, grant.ReadOnly || company.IsClosed);
    }

    public async Task<WayIn?> FindPlatformAsync(RecordId userId, CancellationToken ct) =>
        await companies.FindPlatformAsync(ct) is { } platform && await IsMemberAsync(userId, platform.Place.TenantId, ct)
            ? new WayIn(platform.Place, ActorKind.User, null, false)
            : null;

    public Task<string?> FindAsync(RecordId userId, CancellationToken ct) =>
        db.Users.Where(u => u.Id == userId).Select(u => u.Name).SingleOrDefaultAsync(ct)!;

    private Task<bool> IsMemberAsync(RecordId userId, int tenantId, CancellationToken ct) =>
        db.Memberships.AnyAsync(m => m.UserId == userId && m.TenantId == tenantId && m.State == MembershipState.Active, ct);
}
