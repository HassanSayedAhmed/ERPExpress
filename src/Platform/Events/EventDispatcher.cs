using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Erp.Platform.Events;

/// <summary>
/// Gives waiting events to their listeners. For one record and one listener they go in order: if one fails,
/// the later ones of that record wait. Other records do not.
/// </summary>
public sealed partial class EventDispatcher(IServiceScopeFactory scopes, IEnumerable<ListenerTypes> listeners, IClock clock, ILogger<EventDispatcher> log)
{
    public const int MaxTries = 12;

    private readonly Dictionary<string, Type> _listeners = listeners.ToDictionary(l => l.Name, l => l.Implementation, StringComparer.Ordinal);

    /// <summary>Delivers all that can go now for one company. Gives the number that succeeded.</summary>
    public async Task<int> DeliverAsync(CompanyPlace company, CancellationToken ct = default)
    {
        var done = 0;
        while (!ct.IsCancellationRequested)
        {
            var next = await ReadyAsync(company, ct);
            if (next.Count == 0)
            {
                break;
            }

            foreach (var (eventId, listener) in next)
            {
                done += await DeliverOneAsync(company, eventId, listener, ct) ? 1 : 0;
            }
        }

        return done;
    }

    private async Task<List<(RecordId EventId, string Listener)>> ReadyAsync(CompanyPlace company, CancellationToken ct)
    {
        await using var scope = Open(company);
        var db = scope.ServiceProvider.GetRequiredService<EventContext>();
        var now = clock.UtcNow;
        var open = db.Deliveries.AsNoTracking().Where(d => d.State != DeliveryState.Done);
        var ready = await open
            .Where(d => d.State == DeliveryState.Waiting && d.NextTryAt <= now)
            .Where(d => !open.Any(o => o.Listener == d.Listener && o.RecordKind == d.RecordKind && o.RecordId == d.RecordId && o.EventId < d.EventId))
            .OrderBy(d => d.EventId).Take(200)
            .Select(d => new { d.EventId, d.Listener })
            .ToListAsync(ct);
        return [.. ready.Where(d => _listeners.ContainsKey(d.Listener)).Select(d => (d.EventId, d.Listener))];
    }

    private async Task<bool> DeliverOneAsync(CompanyPlace company, RecordId eventId, string listener, CancellationToken ct)
    {
        try
        {
            await using var scope = Open(company);
            var db = scope.ServiceProvider.GetRequiredService<EventContext>();
            var delivered = false;
            await db.Session.InTransactionAsync(
                async inner =>
                {
                    // The lock makes a second worker wait here, and then find the event done.
                    var delivery = await db.Deliveries.FromSql(
                        $"select * from evt.EventDelivery with (updlock, rowlock) where EventId = {eventId.Value} and Listener = {SqlCode.Of(listener)}").SingleAsync(inner);
                    if (delivery.State != DeliveryState.Waiting)
                    {
                        return;
                    }

                    var happened = await db.Events.AsNoTracking().SingleAsync(e => e.Id == eventId, inner);
                    var handler = (IEventListener)scope.ServiceProvider.GetRequiredService(_listeners[listener]);
                    await handler.HandleAsync(happened, inner);
                    delivery.State = DeliveryState.Done;
                    delivery.Error = null;
                    await db.SaveChangesAsync(inner);
                    delivered = true;
                },
                ct);
            return delivered;
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            LogFailed(log, e, listener, eventId.Value);
            await NoteFailureAsync(company, eventId, listener, e, ct);
            return false;
        }
    }

    private async Task NoteFailureAsync(CompanyPlace company, RecordId eventId, string listener, Exception e, CancellationToken ct)
    {
        await using var scope = Open(company);
        var db = scope.ServiceProvider.GetRequiredService<EventContext>();
        var delivery = await db.Deliveries.SingleAsync(d => d.EventId == eventId && d.Listener == listener, ct);
        delivery.Tries++;
        delivery.State = delivery.Tries >= MaxTries ? DeliveryState.Failed : DeliveryState.Waiting;
        delivery.NextTryAt = clock.UtcNow.AddSeconds(Math.Min(Math.Pow(2, delivery.Tries), 3600));
        // The type only. A message can hold a value that a person typed.
        delivery.Error = e.GetType().Name;
        await db.SaveChangesAsync(ct);
    }

    private AsyncServiceScope Open(CompanyPlace company)
    {
        var scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CallContext>().Enter(company);
        return scope;
    }

    [LoggerMessage(LogLevel.Error, "{Listener} failed on event {EventId}")]
    private static partial void LogFailed(ILogger log, Exception e, string listener, long eventId);
}
