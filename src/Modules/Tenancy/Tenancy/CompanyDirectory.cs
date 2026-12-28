using System.Linq.Expressions;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Erp.Tenancy.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Tenancy;

public sealed class CompanyDirectory(TenancyContext db) : ICompanyDirectory
{
    public async Task<CompanyRecord?> FindAsync(string code, CancellationToken ct = default) =>
        (await ReadAsync(t => t.Code == code, ct)).SingleOrDefault();

    public Task<IReadOnlyList<CompanyRecord>> FindManyAsync(IReadOnlyCollection<int> tenantIds, CancellationToken ct = default) =>
        ReadAsync(t => tenantIds.Contains(t.Id), ct);

    public async Task<CompanyRecord?> FindPlatformAsync(CancellationToken ct = default) =>
        (await ReadAsync(t => t.Kind == TenantKind.Platform, ct)).SingleOrDefault();

    public Task<IReadOnlyList<CompanyRecord>> ListAsync(CancellationToken ct = default) => ReadAsync(t => true, ct);

    private async Task<IReadOnlyList<CompanyRecord>> ReadAsync(Expression<Func<Tenant, bool>> which, CancellationToken ct) =>
        await db.Tenants.AsNoTracking().Where(which)
            .Join(db.DataStores, t => t.DataStoreId, s => s.Id, (t, s) => new { t, s.Name })
            .OrderBy(x => x.t.Id)
            .Select(x => new CompanyRecord(
                new CompanyPlace(x.t.Id, x.t.Code, x.Name, x.t.Environment == TenantEnvironment.Sandbox, x.t.Kind == TenantKind.Platform),
                new Text2(x.t.NameAr, x.t.NameEn), x.t.TimeZone, x.t.Status, x.t.StatusReason, x.t.OwnerUserId, x.t.MarketCode))
            .ToListAsync(ct);
}
