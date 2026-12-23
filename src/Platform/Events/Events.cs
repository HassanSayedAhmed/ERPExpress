using System.Reflection;
using System.Text.Json;
using Erp.Kernel.Events;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Platform.Events;

/// <summary>An event that a module declares. A new shape of <paramref name="Data"/> gets a new version.</summary>
public sealed record EventType(string Name, int Version, Type Data)
{
    public bool IsMoney => Data.IsAssignableTo(typeof(IMoneyEvent));
}

/// <summary>A part of the system that reacts to events. It gets each event at least once, so a repeat must change nothing.</summary>
public interface IEventListener
{
    /// <summary>Runs in the company of the event and in one transaction with "delivered".</summary>
    Task HandleAsync(BusinessEvent happened, CancellationToken ct);
}

/// <summary>What happened, to which record, and where.</summary>
public sealed record NewEvent(string Type, string RecordKind, RecordId RecordId, object Data)
{
    public RecordId? LegalEntityId { get; init; }
    public RecordId? BranchId { get; init; }
    public RecordId? StorefrontId { get; init; }

    /// <summary>The settings time of the document, if it has one.</summary>
    public DateTime? ConfigAt { get; init; }
}

public sealed class EventCatalogue
{
    private readonly Dictionary<string, EventType> _types;
    private readonly ILookup<string, string> _listeners;

    public EventCatalogue(IEnumerable<EventType> types, IEnumerable<ListenerTypes> listeners)
    {
        _types = types.ToDictionary(t => t.Name, StringComparer.Ordinal);
        if (_types.Values.FirstOrDefault(t => PersonalFields(t.Data).Any()) is { } personal)
        {
            throw new InvalidOperationException($"The event {personal.Name} holds a personal field (T-14).");
        }

        _listeners = listeners.SelectMany(l => l.Types.Select(type => (type, l.Name))).ToLookup(x => x.type, x => x.Name, StringComparer.Ordinal);
        if (_listeners.FirstOrDefault(l => !_types.ContainsKey(l.Key)) is { } unknown)
        {
            throw new InvalidOperationException($"{unknown.First()} listens to «{unknown.Key}», and no module declares it.");
        }
    }

    public EventType Find(string name) => _types.TryGetValue(name, out var type)
        ? type
        : throw new InvalidOperationException($"The event «{name}» is not declared by any module.");

    public IEnumerable<string> ListenersOf(string name) => _listeners[name];

    private static IEnumerable<PropertyInfo> PersonalFields(Type data) =>
        data.GetProperties().Where(p => p.GetCustomAttribute<PersonalAttribute>() is not null);
}

/// <summary>A listener as data, so that publishing does not build it. Never change a name: the deliveries are saved with it.</summary>
public sealed record ListenerTypes(string Name, IReadOnlyCollection<string> Types, Type Implementation);

public interface IEvents
{
    /// <summary>Only inside the transaction of the change: both are saved, or none.</summary>
    Task PublishAsync(NewEvent happened, CancellationToken ct = default);

    /// <summary>For a feature that ships later, such as accounting: every event of these types, oldest first.</summary>
    IAsyncEnumerable<BusinessEvent> ReadFromStartAsync(IReadOnlyCollection<string> types, RecordId after = default);
}

public sealed class EventWriter(EventContext db, EventCatalogue catalogue, CallContext call, IClock clock, IRecordIdMaker ids) : IEvents
{
    public async Task PublishAsync(NewEvent happened, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(happened);
        if (!db.Session.InTransaction)
        {
            throw new InvalidOperationException("Publish inside the transaction of the change (T-08).");
        }

        var type = catalogue.Find(happened.Type);
        if (happened.Data.GetType() != type.Data)
        {
            throw new InvalidOperationException($"The event {type.Name} carries {type.Data.Name}, not {happened.Data.GetType().Name}.");
        }

        if (type.IsMoney && happened.LegalEntityId is null)
        {
            throw new InvalidOperationException($"The money event {type.Name} needs its legal entity.");
        }

        var now = clock.UtcNow;
        var saved = new BusinessEvent
        {
            Id = ids.Next(),
            Type = type.Name,
            Version = type.Version,
            RecordKind = happened.RecordKind,
            RecordId = happened.RecordId,
            At = now,
            ActorId = call.Person?.UserId,
            LegalEntityId = happened.LegalEntityId,
            BranchId = happened.BranchId,
            StorefrontId = happened.StorefrontId,
            IsMoney = type.IsMoney,
            Data = JsonSerializer.Serialize(happened.Data, type.Data, JsonSerializerOptions.Web),
            ConfigAt = happened.ConfigAt ?? now,
        };
        db.Events.Add(saved);
        db.Deliveries.AddRange(catalogue.ListenersOf(type.Name).Select(listener => new EventDelivery
        {
            EventId = saved.Id,
            Listener = listener,
            RecordKind = saved.RecordKind,
            RecordId = saved.RecordId,
            NextTryAt = now,
        }));
        await db.SaveChangesAsync(ct);
    }

    public IAsyncEnumerable<BusinessEvent> ReadFromStartAsync(IReadOnlyCollection<string> types, RecordId after = default) =>
        db.Events.AsNoTracking().Where(e => types.Contains(e.Type) && e.Id > after).OrderBy(e => e.Id).AsAsyncEnumerable();
}
