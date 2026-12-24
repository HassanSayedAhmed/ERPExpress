using System.Collections.Concurrent;
using Erp.Customization.Contracts;
using Erp.Customization.Items;
using Erp.Kernel.Events;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.Platform.Events;
using Erp.TestKits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Erp.Platform.IntegrationTests;

public sealed record NoteChanged(int Step);

public sealed record NotePaid(Money Amount, PartyRef? OtherParty) : IMoneyEvent;

/// <summary>Writes down what it got, in the store itself, so a repeat would show as a second row.</summary>
public sealed class NoteListener(IConfigItems items, NoteListener.Notebook notebook) : IEventListener
{
    public const string Name = "test.notes";

    public async Task HandleAsync(BusinessEvent happened, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(happened);
        if (notebook.Refuse.ContainsKey(happened.Id))
        {
            throw new InvalidOperationException("Not now.");
        }

        await Task.Delay(20, ct);
        await items.ApplyAsync(NoteType.Kind, $"seen-{happened.Id}", NoteType.Body("seen"), "تجربة", ct: ct);
        notebook.Seen.Enqueue((happened.RecordId, happened.Id));
    }

    public sealed class Notebook
    {
        public ConcurrentQueue<(RecordId Record, RecordId Event)> Seen { get; } = new();
        public ConcurrentDictionary<RecordId, bool> Refuse { get; } = new();
    }
}

/// <summary>The lines that a host would write.</summary>
internal sealed class KeptLines : ILoggerProvider, ILogger
{
    public ConcurrentQueue<string> Lines { get; } = new();

    public ILogger CreateLogger(string categoryName) => this;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
        Lines.Enqueue(formatter(state, exception));

    public void Dispose()
    {
    }
}

/// <summary>T015: saved with its change or not at all, in order for each record, and a repeat changes nothing.</summary>
public sealed class EventTests(TestDatabase database)
{
    private const string Changed = "test.note_changed";
    private const string Paid = "test.note_paid";

    [Fact]
    public async Task An_event_is_saved_with_its_change_or_not_at_all()
    {
        await using var services = Build(out _);
        var record = NewId(services);
        await using (var scope = await database.InAsync(TestDatabase.Volt, services))
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => Store(scope).InTransactionAsync(async ct =>
            {
                await scope.ServiceProvider.GetRequiredService<IConfigItems>().ApplyAsync(NoteType.Kind, $"lost-{record}", NoteType.Body("x"), "تجربة", ct: ct);
                await PublishAsync(scope, record, 1);
                throw new InvalidOperationException("The change fails after the event.");
            }));
        }

        await using var after = await database.InAsync(TestDatabase.Volt, services);
        Assert.False(await after.ServiceProvider.GetRequiredService<EventContext>().Events.AnyAsync(e => e.RecordId == record));
        Assert.False(await after.ServiceProvider.GetRequiredService<CustomizationContext>().Items.AnyAsync(i => i.Key == $"lost-{record}"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => PublishAsync(after, record, 1));
    }

    [Fact]
    public async Task A_listener_gets_the_events_of_a_record_in_order_and_one_fault_holds_only_its_record()
    {
        await using var services = Build(out var notebook);
        var (first, second) = (NewId(services), NewId(services));
        var firstEvents = await PublishManyAsync(services, first, 3);
        var secondEvents = await PublishManyAsync(services, second, 3);
        notebook.Refuse[firstEvents[1]] = true;

        await DeliverAsync(services);
        Assert.Equal(firstEvents[..1], SeenOf(notebook, first));
        Assert.Equal(secondEvents, SeenOf(notebook, second));

        notebook.Refuse.Clear();
        await DeliverAsync(services);
        Assert.Equal(firstEvents[..1], SeenOf(notebook, first)); // It waits a little before the next try.

        database.Clock.Add(TimeSpan.FromMinutes(1));
        await DeliverAsync(services);
        Assert.Equal(firstEvents, SeenOf(notebook, first));
    }

    [Fact]
    public async Task Two_workers_and_a_repeat_deliver_each_event_once()
    {
        await using var services = Build(out var notebook);
        var record = NewId(services);
        var events = await PublishManyAsync(services, record, 5);

        await Task.WhenAll(DeliverAsync(services), DeliverAsync(services));
        await DeliverAsync(services);
        Assert.Equal(events, SeenOf(notebook, record));
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        var ids = events.Select(e => $"seen-{e}").ToList();
        var versions = scope.ServiceProvider.GetRequiredService<CustomizationContext>();
        Assert.Equal(5, await versions.Versions.CountAsync(v => versions.Items.Any(i => i.Id == v.ItemId && ids.Contains(i.Key))));
    }

    [Fact]
    public async Task After_too_many_faults_a_person_must_look()
    {
        await using var services = Build(out var notebook);
        var record = NewId(services);
        var events = await PublishManyAsync(services, record, 2);
        notebook.Refuse[events[0]] = true;
        for (var i = 0; i < EventDispatcher.MaxTries; i++)
        {
            await DeliverAsync(services);
            database.Clock.Add(TimeSpan.FromHours(2));
        }

        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        var deliveries = scope.ServiceProvider.GetRequiredService<EventContext>().Deliveries.Where(d => d.RecordId == record);
        var states = await deliveries.OrderBy(d => d.EventId).Select(d => new { d.State, d.Error }).ToListAsync();
        Assert.Equal([DeliveryState.Failed, DeliveryState.Waiting], states.Select(s => s.State));
        Assert.Equal(nameof(InvalidOperationException), states[0].Error);

        // The second event waits for ever behind the first. Left there, it would show in the tests that run later.
        await deliveries.ExecuteUpdateAsync(d => d.SetProperty(x => x.State, DeliveryState.Done));
    }

    [Fact]
    public async Task The_worker_finds_the_companies_that_wait()
    {
        await using var services = Build(out _);
        await PublishManyAsync(services, NewId(services), 1);
        var waiting = await services.GetRequiredService<CrossCompanyReader>().CompaniesWithWaitingEventsAsync("shared", database.Clock.UtcNow.AddSeconds(5), default);
        Assert.Equal([await database.TenantIdAsync(TestDatabase.Volt)], waiting);
        await DeliverAsync(services);
        Assert.Empty(await services.GetRequiredService<CrossCompanyReader>().CompaniesWithWaitingEventsAsync("shared", database.Clock.UtcNow, default));
    }

    [Fact]
    public async Task Each_use_of_the_cross_company_user_is_kept_in_the_log_of_a_live_server()
    {
        using var log = new KeptLines();
        // Information is the level of both hosts (appsettings.json).
        await using var services = database.NewServices(s => s.AddLogging(l => l.SetMinimumLevel(LogLevel.Information).AddProvider(log))).BuildServiceProvider();
        await services.GetRequiredService<CrossCompanyReader>().CompaniesWithWaitingEventsAsync("shared", database.Clock.UtcNow, default);
        Assert.Contains(log.Lines, l => l.Contains("CompaniesWithWaitingEventsAsync on shared", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_money_event_carries_its_amount_and_place_and_can_be_read_from_the_start()
    {
        await using var services = Build(out _);
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        var events = scope.ServiceProvider.GetRequiredService<IEvents>();
        var record = NewId(services);
        var paid = new NotePaid(new Money(749, "EGP"), new PartyRef("customer", new RecordId(5)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Store(scope).InTransactionAsync(ct => events.PublishAsync(new NewEvent(Paid, "note", record, paid), ct)));
        await Store(scope).InTransactionAsync(ct => events.PublishAsync(new NewEvent(Paid, "note", record, paid) { LegalEntityId = new RecordId(3) }, ct));

        var found = new List<BusinessEvent>();
        await foreach (var e in events.ReadFromStartAsync([Paid]))
        {
            found.Add(e);
        }

        var one = Assert.Single(found);
        Assert.True(one.IsMoney);
        Assert.Contains("749.00", one.Data, StringComparison.Ordinal);
    }

    private ServiceProvider Build(out NoteListener.Notebook notebook)
    {
        var book = notebook = new NoteListener.Notebook();
        return database.NewServices(s => s
            .AddEvent<NoteChanged>(Changed).AddEvent<NotePaid>(Paid)
            .AddListener<NoteListener>(NoteListener.Name, Changed)
            .AddSingleton(book)).BuildServiceProvider();
    }

    private static RecordId NewId(IServiceProvider services) => services.GetRequiredService<IRecordIdMaker>().Next();

    private static CompanyStore Store(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<CompanyStore>();

    private static Task PublishAsync(AsyncServiceScope scope, RecordId record, int step) =>
        scope.ServiceProvider.GetRequiredService<IEvents>().PublishAsync(new NewEvent(Changed, "note", record, new NoteChanged(step)));

    private async Task<List<RecordId>> PublishManyAsync(IServiceProvider services, RecordId record, int count)
    {
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        for (var i = 0; i < count; i++)
        {
            await Store(scope).InTransactionAsync(_ => PublishAsync(scope, record, i));
        }

        return await scope.ServiceProvider.GetRequiredService<EventContext>().Events.Where(e => e.RecordId == record).OrderBy(e => e.Id).Select(e => e.Id).ToListAsync();
    }

    private async Task DeliverAsync(IServiceProvider services)
    {
        await using var scope = await database.InAsync(TestDatabase.Volt, services);
        await services.GetRequiredService<EventDispatcher>().DeliverAsync(scope.ServiceProvider.GetRequiredService<Context.CallContext>().Company);
    }

    private static List<RecordId> SeenOf(NoteListener.Notebook notebook, RecordId record) => [.. notebook.Seen.Where(s => s.Record == record).Select(s => s.Event)];
}
