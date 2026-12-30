using System.Reflection;
using Erp.Configuration.Access;
using Erp.Configuration.Api;
using Erp.Configuration.Api.Admin;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Changes;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Configuration.Resolution;
using Erp.Platform.Data;
using Erp.Platform.Http;
using Erp.Platform.Modules;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration;

public sealed class ConfigurationModule : IModule
{
    public string Name => "Configuration";

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        foreach (var module in ModuleList.Names)
        {
            AddManifest(services, module);
        }

        services.AddPlatformContext<PlatformSettingsContext>().AddCompanyContext<CompanySettingsContext>();
        services.AddScoped<Func<CompanySettingsContext>>(p => p.GetRequiredService<CompanySettingsContext>);
        services.AddScoped<PlatformSettingsReader>().AddScoped<CompanySettingsReader>();
        services.AddSingleton<EveryCompanyReader>().AddSingleton<EveryCompany>().AddSingleton<SettingsCache>();
        services.AddScoped<ISettings, Settings>().AddScoped<IConfigVersion, CallConfigVersion>();
        services.AddScoped<ManifestLoader>().AddScoped<ChangeService>();
        services.AddScoped<PlatformChangeStore>().AddScoped<CompanyChangeStore>().AddSingleton<SituationReader>();
        services.AddScoped<ExplainValue>().AddScoped<SettingList>();
        foreach (var rule in typeof(ConfigurationModule).Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && t.IsAssignableTo(typeof(ISettingRule))))
        {
            services.AddSingleton(typeof(ISettingRule), rule);
        }

        services.AddScoped<IFeatureAccess, FeatureAccess>().AddScoped<OpenForm>().AddSingleton<FeatureRoutes>().AddSingleton<FormTimes>();
        // Another module brings its own later in the list, and the last one counts.
        services.AddScoped<IRoleReach, EveryRoleFull>().AddScoped<IServicePayments, EveryServicePaid>();
        services.AddSingleton<IModuleAnswers, ConfigurationAnswers>();
        services.AddOptions<WatchSettings>().Bind(configuration.GetSection(WatchSettings.Section));
        services.AddHostedService<SettingsWatch>();
    }

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        ConfigEndpoints.Map(routes);
        SettingEndpoints.Map(routes);
        ChangeEndpoints.Map(routes);
    }

    /// <summary>The settings.json of a module travels inside its program.</summary>
    private static void AddManifest(IServiceCollection services, string module)
    {
        using var file = Assembly.Load($"Erp.{module}").GetManifestResourceStream("settings.json");
        if (file is not null)
        {
            using var reader = new StreamReader(file);
            services.AddSingleton(new ManifestSource(module, reader.ReadToEnd()));
        }
    }
}
