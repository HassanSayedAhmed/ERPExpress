using Erp.Api;
using Erp.Platform;
using Erp.Platform.Jobs;
using Erp.Worker;
using Erp.Worker.Jobs;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Erp.ArchitectureTests;

/// <summary>Each host has every service that its parts ask for. In Development, the build of the host checks it.</summary>
public sealed class HostTests
{
    private static readonly Dictionary<string, string?> Settings = new()
    {
        ["ServerNumber"] = "1", [SecretKeys.Folder] = Path.Combine(Path.GetTempPath(), "erp-host-test"), ["Stores:Platform"] = "Server=none",
    };

    [Fact]
    public void The_api_is_complete()
    {
        using var app = (IDisposable)ApiHost.Create(["--environment", "Development"], b => b.Configuration.AddInMemoryCollection(Settings));
        Assert.NotNull(app);
    }

    [Fact]
    public void The_worker_is_complete_and_can_make_every_job()
    {
        using var worker = WorkerHost.Create(["--environment", "Development"], b => b.Configuration.AddInMemoryCollection(Settings));
        Assert.Contains(worker.Services.GetServices<IHostedService>(), h => h.GetType().Name == "ScheduleAtStart");
        var names = worker.Services.GetServices<DailyJobType>().Select(j => j.Name).ToList();
        Assert.Contains("seal_audit", names);
        Assert.Equal(names.Count, names.Distinct().Count());
        Assert.NotNull(worker.Services.GetRequiredService<WorkerSettings>());
    }
}
