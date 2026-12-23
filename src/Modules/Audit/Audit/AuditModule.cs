using Erp.Audit.Data;
using Erp.Audit.Jobs;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Modules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Audit;

public sealed class AuditModule : IModule
{
    public string Name => "Audit";

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddCompanyContext<AuditContext>().AddPlatformContext<PlatformAuditContext>();
        services.AddScoped(p => new AuditWriter(
            p.GetRequiredService<AuditContext>, p.GetRequiredService<PlatformAuditContext>,
            p.GetRequiredService<CallContext>(), p.GetRequiredService<IClock>(), p.GetRequiredService<IRecordIdMaker>()));
        services.AddScoped<IChangeRecorder>(p => p.GetRequiredService<AuditWriter>());
        services.AddScoped<IAuditLog>(p => p.GetRequiredService<AuditWriter>());
        services.AddOptions<SealSettings>().Bind(configuration.GetSection(SealSettings.Section));
        services.AddSingleton<ISealCopy, FolderSealCopy>();
        services.AddDailyJob<SealDayJob>();
    }
}
