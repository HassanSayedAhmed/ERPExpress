using Erp.Platform.Data;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.Extensions.Options;

namespace Erp.Worker.Jobs;

public sealed class WorkerSettings
{
    public const string Section = "Worker";

    /// <summary>How often waiting events are looked for.</summary>
    public int EventDeliverySeconds { get; set; } = 5;

    /// <summary>How often waiting emails are looked for. A person waits for a code, so it is short.</summary>
    public int EmailDeliverySeconds { get; set; } = 5;

    public int Workers { get; set; } = 4;
}

public static class JobRegistration
{
    /// <summary>The migrator makes these tables, so the worker needs no right to change the database.</summary>
    public const string Schema = "job";

    public static IServiceCollection AddJobs(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var settings = configuration.GetSection(WorkerSettings.Section).Get<WorkerSettings>() ?? new WorkerSettings();
        services.AddSingleton(settings);
        services.AddHangfire((provider, hangfire) => hangfire
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(
                provider.GetRequiredService<IOptions<StoreSettings>>().Value.Platform,
                new SqlServerStorageOptions { SchemaName = Schema, PrepareSchemaIfNecessary = false }));
        services.AddHangfireServer(server =>
        {
            server.WorkerCount = settings.Workers;
            server.SchedulePollingInterval = TimeSpan.FromSeconds(Math.Max(1, Math.Min(settings.EventDeliverySeconds, settings.EmailDeliverySeconds)));
        });
        services.AddScoped<DailyJobRunner>().AddScoped<EventDeliveryJob>().AddScoped<EmailDeliveryJob>().AddScoped<ScheduleJob>();
        return services.AddHostedService<ScheduleAtStart>();
    }
}
