using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Modules;
using Erp.Tenancy.Contracts;
using Erp.Tenancy.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Tenancy;

public sealed class TenancyModule : IModule
{
    public string Name => "Tenancy";

    public void AddServices(IServiceCollection services, IConfiguration configuration) => services
        .AddPlatformContext<TenancyContext>()
        .AddScoped<ICompanyDirectory, CompanyDirectory>()
        .AddScoped<IAccessGrants, AccessGrants>();
}
