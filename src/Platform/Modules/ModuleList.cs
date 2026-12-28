using System.Reflection;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform.Modules;

/// <summary>What a module gives to every host. Its features and settings are data, in the settings.json beside it (010 module-manifest).</summary>
public interface IModule
{
    string Name { get; }

    void AddServices(IServiceCollection services, IConfiguration configuration);

    /// <summary>Called by the API host only.</summary>
    void MapEndpoints(IEndpointRouteBuilder routes)
    {
    }
}

/// <summary>The one list of modules. Every host loads the same ones, in this order.</summary>
public static class ModuleList
{
    public static readonly IReadOnlyList<string> Names =
    [
        "Configuration", "Tenancy", "Access", "Organization", "Customization",
        "Approvals", "Audit", "Messaging", "Wallet", "Workspace",
    ];

    /// <summary>A module that is still empty has no <see cref="IModule"/> yet, and is skipped.</summary>
    public static IReadOnlyList<IModule> Load() =>
        [.. Names
            .Select(name => Assembly.Load($"Erp.{name}"))
            .SelectMany(a => a.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && t.IsAssignableTo(typeof(IModule))))
            .Select(t => (IModule)Activator.CreateInstance(t)!)];
}
