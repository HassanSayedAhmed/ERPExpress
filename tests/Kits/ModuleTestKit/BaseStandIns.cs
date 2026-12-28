using System.Collections.Concurrent;
using Erp.Audit;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Email;
using Erp.Platform.Events;
using Erp.Platform.Http;

namespace Erp.TestKits;

public sealed class StandInCompanies : ICompanyDirectory
{
    private readonly ConcurrentDictionary<int, CompanyRecord> _companies = new();

    /// <summary>Adds a company, or changes the one with the same number.</summary>
    public CompanyRecord Add(
        string code, int tenantId, TenantStatus status = TenantStatus.Active, string timeZone = "Africa/Cairo",
        bool isSandbox = false, bool isPlatform = false, string? statusReason = null, RecordId? ownerUserId = null, string marketCode = "eg") =>
        _companies[tenantId] = new CompanyRecord(
            new CompanyPlace(tenantId, code, "shared", isSandbox, isPlatform), new Text2(code, code), timeZone, status, statusReason, ownerUserId, marketCode);

    public Task<CompanyRecord?> FindAsync(string code, CancellationToken ct = default) =>
        Task.FromResult(_companies.Values.SingleOrDefault(c => string.Equals(c.Place.Code, code, StringComparison.OrdinalIgnoreCase)));

    public Task<IReadOnlyList<CompanyRecord>> FindManyAsync(IReadOnlyCollection<int> tenantIds, CancellationToken ct = default) =>
        Task.FromResult(InOrder(c => tenantIds.Contains(c.Place.TenantId)));

    public Task<CompanyRecord?> FindPlatformAsync(CancellationToken ct = default) =>
        Task.FromResult(_companies.Values.SingleOrDefault(c => c.Place.IsPlatform));

    public Task<IReadOnlyList<CompanyRecord>> ListAsync(CancellationToken ct = default) => Task.FromResult(InOrder(_ => true));

    private IReadOnlyList<CompanyRecord> InOrder(Func<CompanyRecord, bool> which) =>
        [.. _companies.Values.Where(which).OrderBy(c => c.Place.TenantId)];
}

public sealed class StandInPeople : IPersonNames
{
    private readonly ConcurrentDictionary<RecordId, string> _names = new();

    public void Add(RecordId userId, string name) => _names[userId] = name;

    public Task<string?> FindAsync(RecordId userId, CancellationToken ct) => Task.FromResult(_names.GetValueOrDefault(userId));
}

public sealed class StandInConfigVersion : IConfigVersion
{
    public string? Current { get; set; } = "0";

    public ValueTask<string?> FindAsync(CancellationToken ct = default) => ValueTask.FromResult(Current);
}

/// <param name="TenantId">Null in the log of the platform.</param>
public sealed record AuditLineSeen(
    AuditStore Store, int? TenantId, string Action, string RecordKind, RecordId? RecordId, string? Label, string? Reason, RecordId? ActorId);

/// <summary>What the module asked to log by itself. The lines of changed records come from the base, and need the real log.</summary>
public sealed class AuditLines
{
    private readonly ConcurrentQueue<AuditLineSeen> _lines = new();

    public IReadOnlyList<AuditLineSeen> All => [.. _lines];

    internal void Add(AuditLineSeen line) => _lines.Enqueue(line);
}

internal sealed class StandInAuditLog(AuditLines lines, CallContext call) : IAuditLog
{
    public Task LogAsync(
        AuditStore store, string action, string recordKind, RecordId? recordId, string? label = null, string? reason = null, CancellationToken ct = default)
    {
        int? tenant = store == AuditStore.Company ? call.Company.TenantId : null;
        lines.Add(new AuditLineSeen(store, tenant, action, recordKind, recordId, label, ReasonCheck.Checked(reason ?? call.Reason), call.Person?.UserId));
        return Task.CompletedTask;
    }
}

/// <summary>
/// The events of every company, in the order they came. An event stays here also when its transaction fails later:
/// a test about that needs the real service.
/// </summary>
public sealed class PublishedEvents
{
    private readonly ConcurrentQueue<(int TenantId, BusinessEvent Event)> _events = new();

    public IReadOnlyList<BusinessEvent> Of(int tenantId) => [.. _events.Where(e => e.TenantId == tenantId).Select(e => e.Event)];

    internal void Add(int tenantId, BusinessEvent happened) => _events.Enqueue((tenantId, happened));
}

internal sealed class StandInEvents(StandIns all, EventCatalogue catalogue, CallContext call, CompanyStore store) : IEvents
{
    public Task PublishAsync(NewEvent happened, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(happened);
        var tenant = call.Company.TenantId;
        if (all.HasDatabase && !store.InTransaction)
        {
            throw new InvalidOperationException("Publish inside the transaction of the change (T-08).");
        }

        all.Events.Add(tenant, BusinessEvent.From(happened, catalogue.Check(happened), all.Ids.Next(), call.Person?.UserId, all.Clock.UtcNow));
        return Task.CompletedTask;
    }

    public async IAsyncEnumerable<BusinessEvent> ReadFromStartAsync(IReadOnlyCollection<string> types, RecordId after = default)
    {
        await Task.CompletedTask;
        foreach (var happened in all.Events.Of(call.Company.TenantId).Where(e => types.Contains(e.Type) && e.Id > after).OrderBy(e => e.Id))
        {
            yield return happened;
        }
    }
}

/// <summary>The emails that wait to be sent. As with events, one stays here also when its transaction fails later.</summary>
public sealed class QueuedEmails
{
    private readonly ConcurrentQueue<NewEmail> _emails = new();

    public IReadOnlyList<NewEmail> All => [.. _emails];

    internal void Add(NewEmail email) => _emails.Enqueue(email);
}

internal sealed class StandInEmailSender(StandIns all, PlatformStore store) : IEmailSender
{
    public Task QueueAsync(NewEmail email, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(email);
        if (all.HasDatabase && !store.InTransaction)
        {
            throw new InvalidOperationException("Queue an email inside the transaction of the change.");
        }

        if (!EmailSender.IsAddress(email.To))
        {
            throw new ArgumentException("This is not one plain email address.", nameof(email));
        }

        all.Emails.Add(email);
        return Task.CompletedTask;
    }
}
