using Erp.Platform.Data;
using Erp.Platform.Modules;
using Erp.Workspace.Api;
using Erp.Workspace.Contracts;
using Erp.Workspace.Data;
using Erp.Workspace.Lists;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Workspace;

public sealed class WorkspaceModule : IModule
{
    public string Name => "Workspace";

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddCompanyContext<WorkspaceContext>();
        services.AddOptions<ListSettings>().Bind(configuration.GetSection(ListSettings.Section));
        services.AddScoped<SavedViews>().AddScoped<ListService>().AddScoped<ILists>(p => p.GetRequiredService<ListService>());
    }

    public void MapEndpoints(IEndpointRouteBuilder routes) => ListEndpoints.Map(routes);
}
