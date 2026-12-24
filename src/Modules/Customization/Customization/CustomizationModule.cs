using Erp.Customization.Api;
using Erp.Customization.Contracts;
using Erp.Customization.Items;
using Erp.Platform.Data;
using Erp.Platform.Modules;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Customization;

public sealed class CustomizationModule : IModule
{
    public string Name => "Customization";

    public void AddServices(IServiceCollection services, IConfiguration configuration) => services
        .AddCompanyContext<CustomizationContext>()
        .AddScoped<IConfigItems, ItemStore>()
        .AddScoped<ItemPages>();

    public void MapEndpoints(IEndpointRouteBuilder routes) => ConfigItemEndpoints.Map(routes);
}
