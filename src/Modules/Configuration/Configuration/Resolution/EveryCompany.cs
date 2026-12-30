using Erp.Platform.Context;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.Resolution;

/// <summary>One company with what its own store says.</summary>
public sealed record CompanyNow(CompanyFacts Facts, CompanySettings Own);

/// <summary>All companies of the platform, from every database, for the effect of a change that reaches many of them. The platform itself is not one of them.</summary>
public sealed class EveryCompany(IServiceScopeFactory scopes, EveryCompanyReader reader)
{
    public async Task<IReadOnlyList<CompanyNow>> ReadAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var companies = (await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().ListAsync(ct)).Where(c => !c.Place.IsPlatform).ToList();
        var stores = await Task.WhenAll(companies.Select(c => c.Place.StoreName).Distinct().Select(async s => (Store: s, Own: await reader.ReadAsync(s, ct))));
        var own = stores.ToDictionary(s => s.Store, s => s.Own);
        return
        [
            .. companies.Select(c => new CompanyNow(
                new CompanyFacts(c.Place.TenantId, c.MarketCode), own[c.Place.StoreName].GetValueOrDefault(c.Place.TenantId) ?? CompanySettings.Empty)),
        ];
    }
}
