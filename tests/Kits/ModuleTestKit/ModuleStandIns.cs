using System.Collections.Concurrent;
using Erp.Access.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Erp.Platform.Context;
using Erp.Tenancy.Contracts;
using Erp.Workspace.Contracts;

namespace Erp.TestKits;

/// <summary>Writes down whose sessions were ended, and why.</summary>
public sealed class StandInSessions : ISessions
{
    private readonly ConcurrentQueue<(RecordId UserId, string Reason)> _ended = new();

    public IReadOnlyList<(RecordId UserId, string Reason)> Ended => [.. _ended];

    public Task EndAllAsync(RecordId userId, string reason, CancellationToken ct = default)
    {
        _ended.Enqueue((userId, reason));
        return Task.CompletedTask;
    }
}

/// <summary>Grants that are active. The time of the test clock ends them, as it does the real ones.</summary>
public sealed class StandInGrants : IAccessGrants
{
    private readonly StandIns _all;
    private readonly ConcurrentQueue<(RecordId UserId, GrantInfo Grant)> _grants = new();
    private readonly ConcurrentDictionary<RecordId, bool> _implementers = new();

    internal StandInGrants(StandIns all) => _all = all;

    /// <summary>False stops the implementer, and then their grants open nothing.</summary>
    public void SetImplementer(RecordId userId, bool isActive = true) => _implementers[userId] = isActive;

    public GrantInfo Add(RecordId userId, int tenantId, GrantKind kind, DateTime endsAt, bool readOnly = false)
    {
        var grant = new GrantInfo(_all.Ids.Next(), tenantId, kind, readOnly, endsAt);
        _grants.Enqueue((userId, grant));
        return grant;
    }

    public async Task<IReadOnlyList<GrantInfo>> ValidAsync(RecordId userId, CancellationToken ct = default)
    {
        var isImplementer = await IsImplementerAsync(userId, ct);
        return [.. _grants
            .Where(g => g.UserId == userId && g.Grant.EndsAt > _all.Clock.UtcNow && (g.Grant.Kind != GrantKind.Implementer || isImplementer))
            .Select(g => g.Grant).OrderBy(g => g.ReadOnly).ThenByDescending(g => g.EndsAt)];
    }

    public Task<bool> IsImplementerAsync(RecordId userId, CancellationToken ct = default) => Task.FromResult(_implementers.GetValueOrDefault(userId));
}

/// <summary>The rows that a list gives. The stand-in checks the permission and cuts the page, and does not filter or sort.</summary>
public sealed class GivenLists
{
    private readonly ConcurrentDictionary<string, (string Permission, IReadOnlyList<object> Rows)> _lists = new();
    private readonly ConcurrentQueue<(string List, ListQuery Query)> _asked = new();

    /// <summary>What was asked of each list, to check that the module passes the filters on.</summary>
    public IReadOnlyList<(string List, ListQuery Query)> Asked => [.. _asked];

    /// <param name="listKey">Such as «shipments».</param>
    /// <param name="permission">As in the source of the list. The service adds «.view».</param>
    /// <param name="rows">In the order that the list gives them.</param>
    public void Give<T>(string listKey, string permission, params T[] rows) where T : class => _lists[listKey] = (permission, rows);

    internal (string Permission, IReadOnlyList<object> Rows)? Find(string listKey) => _lists.TryGetValue(listKey, out var list) ? list : null;

    internal void Ask(string listKey, ListQuery query) => _asked.Enqueue((listKey, query));
}

internal sealed class StandInLists(GivenLists lists, IPermissions can) : ILists
{
    private const int PageSize = 50;

    public async Task<ListPage<T>> PageAsync<T>(string listKey, ListQuery query, CancellationToken ct = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        var list = lists.Find(listKey) ?? throw new DomainException(ErrorCode.NotFound);
        await can.NeedAsync($"{list.Permission}.view", ct);
        lists.Ask(listKey, query);
        return new ListPage<T>([.. list.Rows.Cast<T>().Take(query.Limit ?? PageSize)], null, query.Cursor is null ? list.Rows.Count : null);
    }
}
