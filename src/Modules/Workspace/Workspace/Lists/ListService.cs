using System.Globalization;
using System.Text.Json;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Workspace.Contracts;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Erp.Workspace.Lists;

public sealed record ListColumnInfo(string Key, Text2 Name, ColumnKind Kind, bool CanSort, bool InSearch, bool ShownAtStart, IReadOnlyList<ListOption> Options);

public sealed record ListActionInfo(string Key, Text2 Name);

/// <summary>What a person can do with a list. The shared list of the screens is drawn from it.</summary>
public sealed record ListInfo(string Key, Text2 Name, IReadOnlyList<ListColumnInfo> Columns, IReadOnlyList<ListActionInfo> Actions, bool CanExport, bool CanShareViews, int PageSize);

public enum BulkState
{
    Done,
    Refused,

    /// <summary>A fault stopped the work before this record.</summary>
    NotRun,
}

public sealed record BulkResult(RecordId Id, BulkState State, ErrorCode? Code);

/// <summary>
/// The one service behind every list (FR-042). Each way in checks the permission first.
/// Every export of a list goes through here: permission, columns, limit, audit line. The customer data gate of 010 joins here.
/// </summary>
public sealed partial class ListService(
    IEnumerable<IListSource> sources, SavedViews views, IPermissions can, CallContext call, CompanyStore store, ICompanyDirectory companies,
    IAuditLog audit, IClock clock, IOptions<ListSettings> settings, ILogger<ListService> log) : ILists
{
    public async Task<ListPage<T>> PageAsync<T>(string listKey, ListQuery query, CancellationToken ct = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        var list = (ListRun<T>)await OpenAsync(listKey, ct);
        return await list.PageAsync(await WithViewAsync(list, query, ct), await RulesAsync(ct), ct);
    }

    public async Task<ListInfo> InfoAsync(string listKey, CancellationToken ct)
    {
        var list = await OpenAsync(listKey, ct);
        var actions = new List<ListActionInfo>();
        foreach (var action in list.Actions)
        {
            if (!call.ReadOnly && await can.CanAsync(action.Permission, ct))
            {
                actions.Add(new ListActionInfo(action.Key, action.Name));
            }
        }

        return new ListInfo(
            list.Key, list.Name,
            [.. list.Columns.Values.Select(c => new ListColumnInfo(c.Column.Key, c.Column.Name, c.Kind, c.CanSort, c.Column.InSearch, c.Column.ShownAtStart, c.Column.Options))],
            actions, await can.CanAsync($"{list.Permission}.export", ct), await can.CanAsync(SavedViews.Share, ct), settings.Value.PageSize);
    }

    public async Task<ExportFile> ExportAsync(string listKey, ListQuery query, FileFormat format, bool isEnglish, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        var list = await OpenAsync(listKey, ct);
        await can.NeedAsync($"{list.Permission}.export", ct);
        var columns = query.Columns?.Select(key => list.Columns.GetValueOrDefault(key) ?? throw Wrong("columns", "unknown_column")).Distinct().ToList();
        query = await WithViewAsync(list, query, ct);
        // A view can be older than the list, so a column that is gone is left out. A filter that is gone is refused, because without it the file has more rows.
        columns ??= query.Columns?.Select(key => list.Columns.GetValueOrDefault(key)).OfType<ListColumnRules>().Distinct().ToList();
        if (columns is null or [])
        {
            columns = [.. list.Columns.Values.Where(c => c.Column.ShownAtStart)];
        }

        var rules = await RulesAsync(ct);
        var max = format == FileFormat.Xlsx ? Math.Min(rules.Limits.MaxExportRows, ListFiles.MaxExcelRows) : rules.Limits.MaxExportRows;
        var rows = await list.CellsAsync(query, rules, columns, max, ct);
        if (rows.Count > max)
        {
            throw new DomainException(ListErrors.TooManyRows, fields: new Dictionary<string, string> { ["rows"] = $"max:{max}" });
        }

        var content = new ListFiles(columns, isEnglish, rules.Zone).Write(format, list.Name, rows);
        // The filters are not in the line, because a person can type anything in them.
        await audit.LogAsync(AuditStore.Company, "export", list.Key, null, $"{rows.Count.ToString(CultureInfo.InvariantCulture)} · {format.ToString().ToLowerInvariant()}", ct: ct);
        var day = TimeZoneInfo.ConvertTimeFromUtc(clock.UtcNow, rules.Zone).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return format == FileFormat.Csv
            ? new ExportFile($"{list.Key}-{day}.csv", "text/csv; charset=utf-8", content)
            : new ExportFile($"{list.Key}-{day}.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", content);
    }

    public async Task<IReadOnlyList<BulkResult>> RunAsync(string listKey, string actionKey, IReadOnlyList<RecordId> ids, JsonElement? input, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(ids);
        var list = await OpenAsync(listKey, ct);
        var action = list.Actions.SingleOrDefault(a => a.Key == actionKey) ?? throw new DomainException(ErrorCode.NotFound);
        await can.NeedAsync(action.Permission, ct);
        if (call.ReadOnly)
        {
            throw new DomainException(ErrorCode.NotAllowed);
        }

        if (store.InTransaction)
        {
            // Else a refused record would leave half of its changes in the transaction around it.
            throw new InvalidOperationException("Actions on many records need a transaction for each record.");
        }

        var wanted = ids.Distinct().ToList();
        if (wanted.Count == 0 || wanted.Count > settings.Value.MaxBulkRecords)
        {
            throw Wrong("ids", wanted.Count == 0 ? "value_needed" : $"max_records:{settings.Value.MaxBulkRecords}");
        }

        var seen = await list.SeenAsync(wanted, ct);
        var results = new List<BulkResult>();
        var stopped = false;
        foreach (var id in wanted)
        {
            if (stopped || !seen.Contains(id))
            {
                results.Add(stopped ? new BulkResult(id, BulkState.NotRun, null) : new BulkResult(id, BulkState.Refused, ErrorCode.NotFound));
                continue;
            }

            try
            {
                await store.InTransactionAsync(inner => action.RunAsync(id, input, inner), ct);
                results.Add(new BulkResult(id, BulkState.Done, null));
            }
            catch (DomainException refusal)
            {
                results.Add(new BulkResult(id, BulkState.Refused, refusal.Code));
            }
#pragma warning disable CA1031 // The records before this one are saved, so the person must get the list of what was done.
            catch (Exception fault) when (!ct.IsCancellationRequested)
#pragma warning restore CA1031
            {
                LogFault(log, fault, actionKey, listKey, id);
                results.Add(new BulkResult(id, BulkState.Refused, ErrorCode.Unexpected));
                stopped = true;
            }
        }

        return results;
    }

    public async Task<IReadOnlyList<SavedViewPage>> ViewsAsync(string listKey, CancellationToken ct) =>
        await views.ListAsync((await OpenAsync(listKey, ct)).Key, ct);

    /// <summary>Makes a view, or changes the one with <paramref name="id"/>. Its filters are checked now, so a view that is saved always opens.</summary>
    public async Task<SavedViewPage> SaveViewAsync(string listKey, RecordId? id, SavedViewInput input, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(input);
        var list = await OpenAsync(listKey, ct);
        var content = SavedViews.Read(input);
        if (content.Columns?.FirstOrDefault(c => !list.Columns.ContainsKey(c)) is not null)
        {
            throw Wrong("columns", "unknown_column");
        }

        list.Check(new ListQuery { Filters = content.Filters, Sort = content.Sort }, await RulesAsync(ct));
        return await views.SaveAsync(list.Key, id, content, ct);
    }

    public async Task DeleteViewAsync(string listKey, RecordId id, CancellationToken ct) =>
        await views.DeleteAsync((await OpenAsync(listKey, ct)).Key, id, ct);

    private async Task<ListRun> OpenAsync(string listKey, CancellationToken ct)
    {
        var source = sources.SingleOrDefault(s => s.Key == listKey) ?? throw new DomainException(ErrorCode.NotFound);
        var list = ListRun.For(source);
        await can.NeedAsync($"{list.Permission}.view", ct);
        return list;
    }

    private async Task<ListQuery> WithViewAsync(ListRun list, ListQuery query, CancellationToken ct)
    {
        if (query.View is not { } id)
        {
            return query;
        }

        var view = await views.FindAsync(list.Key, id, ct);
        var filters = view.Filters.ToDictionary();
        foreach (var (name, values) in query.Filters)
        {
            filters[name] = values;
        }

        return query with { Filters = filters, Sort = query.Sort ?? view.Sort, Columns = query.Columns ?? view.Columns };
    }

    private async Task<ListRules> RulesAsync(CancellationToken ct)
    {
        var company = await companies.FindAsync(call.Company.Code, ct) ?? throw new DomainException(ErrorCode.NotFound);
        return new ListRules(TimeZoneInfo.FindSystemTimeZoneById(company.TimeZone), settings.Value);
    }

    private static DomainException Wrong(string field, string code) => new(ErrorCode.NotValid, fields: new Dictionary<string, string> { [field] = code });

    [LoggerMessage(LogLevel.Error, "The action {Action} of the list {List} failed at record {Record}")]
    private static partial void LogFault(ILogger log, Exception e, string action, string list, RecordId record);
}
