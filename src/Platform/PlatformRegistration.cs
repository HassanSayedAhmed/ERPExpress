using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.Platform.Email;
using Erp.Platform.Events;
using Erp.Platform.Http;
using Erp.Platform.Jobs;
using Erp.Platform.Modules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Erp.Platform;

public static class PlatformRegistration
{
    /// <summary>The base and every module. Each host calls this once.</summary>
    public static IReadOnlyList<IModule> AddErp(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddOptions<StoreSettings>().Bind(configuration.GetSection(StoreSettings.Section));
        services.TryAddSingleton<IClock, SystemClock>();
        services.TryAddSingleton<IRecordIdMaker>(p => new RecordIdMaker(
            p.GetRequiredService<IClock>(),
            configuration.GetValue<int?>("ServerNumber") ?? throw new InvalidOperationException("Set ServerNumber. Each running process needs its own (T-06).")));
        services.AddScoped<CallContext>().AddScoped<StoreGuard>().AddScoped<PlatformStore>().AddScoped<CompanyStore>();
        services.TryAddScoped<IPermissions, PlatformMembersOnly>();
        services.AddSingleton<CrossCompanyReader>();
        services.AddEvents();
        services.AddEmail(configuration);
        services.TryAddSingleton<IConfigVersion, NoConfigVersion>();
        services.AddDailyJob<ForgetOldAnswersJob>();
        var modules = ModuleList.Load();
        foreach (var module in modules)
        {
            module.AddServices(services, configuration);
        }

        return modules;
    }

    public static IServiceCollection AddDailyJob<T>(this IServiceCollection services) where T : class, IDailyCompanyJob =>
        services.AddScoped<T>().AddSingleton(new DailyJobType(T.Name, T.At, typeof(T)));
}
