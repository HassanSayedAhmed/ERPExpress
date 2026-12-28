using System.Collections.Concurrent;
using System.Globalization;
using System.Threading.Channels;
using Erp.Configuration.Resolution;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;

namespace Erp.Api.Realtime;

/// <summary>
/// Tells the open screens of a company that its settings changed (010 C-08, FR-056). It sends only the version, the same text as
/// in <c>X-Config-Version</c>. The screen then asks for its settings on a normal call, with the normal checks.
/// The call context checked the session, the company and the site of the page before the connection was made.
/// </summary>
public sealed class ConfigHub(SettingsCache cache, OpenScreens screens) : Hub
{
    public const string Path = "/api/live/config";
    public const string Message = "config_version";

    public static string GroupOf(int tenantId) => string.Create(CultureInfo.InvariantCulture, $"company-{tenantId}");

    public override async Task OnConnectedAsync()
    {
        var call = Context.GetHttpContext()!.RequestServices;
        var tenant = call.GetRequiredService<CallContext>().Company.TenantId;
        // This call lives as long as the screen is open. The check of its session opened a database connection, which goes back now.
        // Otherwise 100 open screens would take them all.
        await call.GetRequiredService<PlatformStore>().CloseAsync();
        await Groups.AddToGroupAsync(Context.ConnectionId, GroupOf(tenant));
        var version = (await cache.GetAsync(tenant)).Version;
        Context.Items[nameof(CompanyPlace.TenantId)] = tenant;
        screens.Opened(tenant, version);
        // A change can come between the first call of the screen and this connection, or while the connection was lost.
        await Clients.Caller.SendAsync(Message, version);
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        if (Context.Items.TryGetValue(nameof(CompanyPlace.TenantId), out var tenant))
        {
            screens.Closed((int)tenant!);
        }

        return Task.CompletedTask;
    }
}

/// <summary>The companies that have a screen open on this server, and the version that was sent to them.</summary>
public sealed class OpenScreens
{
    private readonly ConcurrentDictionary<int, (int Count, string Version)> _companies = new();

    public IReadOnlyCollection<int> Companies => [.. _companies.Keys];

    public void Opened(int tenantId, string version) => _companies.AddOrUpdate(tenantId, (1, version), (_, kept) => (kept.Count + 1, kept.Version));

    public void Closed(int tenantId)
    {
        while (_companies.TryGetValue(tenantId, out var kept))
        {
            if (kept.Count > 1 ? _companies.TryUpdate(tenantId, kept with { Count = kept.Count - 1 }, kept) : _companies.TryRemove(new(tenantId, kept)))
            {
                return;
            }
        }
    }

    /// <summary>True when the screens of this company do not know the version yet.</summary>
    public bool Moved(int tenantId, string version)
    {
        while (_companies.TryGetValue(tenantId, out var kept) && kept.Version != version)
        {
            if (_companies.TryUpdate(tenantId, kept with { Version = version }, kept))
            {
                return true;
            }
        }

        return false;
    }
}

/// <summary>
/// After each check of the settings, and at once after a change of this process, sends the new version to the companies whose
/// version moved. A planned change moves the version when it starts, so it is sent too. Each server sends to its own screens.
/// </summary>
public sealed partial class ConfigPush(SettingsCache cache, OpenScreens screens, IHubContext<ConfigHub> hub, ILogger<ConfigPush> log) : BackgroundService
{
    // One place is enough: the round that comes next reads whatever happened before it.
    private readonly Channel<bool> _wake = Channel.CreateBounded<bool>(new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        cache.Refreshed += Wake;
        try
        {
            await foreach (var _ in _wake.Reader.ReadAllAsync(stoppingToken))
            {
                foreach (var tenant in screens.Companies)
                {
                    try
                    {
                        if ((await cache.GetAsync(tenant, stoppingToken)).Version is var version && screens.Moved(tenant, version))
                        {
                            await hub.Clients.Group(ConfigHub.GroupOf(tenant)).SendAsync(ConfigHub.Message, version, stoppingToken);
                        }
                    }
#pragma warning disable CA1031 // One company must not stop the others. Its screens ask by themselves every 45 seconds.
                    catch (Exception e) when (e is not OperationCanceledException)
#pragma warning restore CA1031
                    {
                        LogNotSent(log, e, tenant);
                    }
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The process stops.
        }
        finally
        {
            cache.Refreshed -= Wake;
        }
    }

    private void Wake(object? sender, EventArgs e) => _wake.Writer.TryWrite(true);

    [LoggerMessage(LogLevel.Warning, "The new settings of company {TenantId} were not sent to its open screens")]
    private static partial void LogNotSent(ILogger log, Exception e, int tenantId);
}

public static class RealtimeRegistration
{
    public static IServiceCollection AddConfigPush(this IServiceCollection services)
    {
        services.AddSignalR();
        return services.AddSingleton<OpenScreens>().AddHostedService<ConfigPush>();
    }

    /// <summary>
    /// WebSocket only. The other ways of SignalR make a new call for each message, without the person and the company of the first
    /// one. Where a network stops WebSocket, the screen has its own question every 45 seconds.
    /// </summary>
    public static void MapConfigPush(this IEndpointRouteBuilder routes) =>
        routes.MapHub<ConfigHub>(ConfigHub.Path, o => o.Transports = HttpTransportType.WebSockets);
}
