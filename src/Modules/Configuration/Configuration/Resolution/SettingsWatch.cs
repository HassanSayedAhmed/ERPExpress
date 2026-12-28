using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Erp.Configuration.Resolution;

/// <summary>Technical numbers of the server. They are not business settings (data-model, the last part).</summary>
public sealed class WatchSettings
{
    public const string Section = "Settings";

    /// <summary>A change of another process is here after this time at most (settings-resolution §6).</summary>
    public int CheckEverySeconds { get; set; } = 10;
}

/// <summary>Runs <see cref="SettingsCache.CheckAsync"/> in every process.</summary>
public sealed partial class SettingsWatch(SettingsCache cache, IOptions<WatchSettings> settings, ILogger<SettingsWatch> log) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(settings.Value.CheckEverySeconds));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await cache.CheckAsync(stoppingToken);
                }
#pragma warning disable CA1031 // One bad round must not end the watch: the screens would keep old settings until a restart.
                catch (Exception e) when (e is not OperationCanceledException)
#pragma warning restore CA1031
                {
                    LogFailed(log, e);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The process stops.
        }
    }

    [LoggerMessage(LogLevel.Error, "A check of the settings failed. The next one runs as usual")]
    private static partial void LogFailed(ILogger log, Exception e);
}
