using Erp.Platform;
using Erp.Worker.Jobs;

namespace Erp.Worker;

/// <summary>Builds the worker. A test builds the same one.</summary>
public static class WorkerHost
{
    public static IHost Create(string[] args, Action<HostApplicationBuilder>? change = null)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.AddLocalSettings();
        change?.Invoke(builder);
        builder.Services.AddErp(builder.Configuration);
        builder.Services.AddSecretKeys(builder.Configuration);
        builder.Services.AddJobs(builder.Configuration);
        return builder.Build();
    }
}
