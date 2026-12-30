using System.Data.Common;
using Erp.Kernel.Ids;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Erp.Platform.Data.RowSecurity;

/// <summary>
/// The only way to read rows of many companies: a separate read-only database user and this short list of named
/// queries (T-05). A new one is added here, where a review sees it. Each use is logged at a level that a live server keeps.
/// </summary>
public sealed partial class CrossCompanyReader(IOptions<StoreSettings> settings, ILogger<CrossCompanyReader> log)
{
    /// <summary>Companies in one database that have events to deliver now.</summary>
    public Task<IReadOnlyList<int>> CompaniesWithWaitingEventsAsync(string store, DateTime now, CancellationToken ct) =>
        ReadAsync(
            store, nameof(CompaniesWithWaitingEventsAsync),
            "select distinct TenantId from evt.EventDelivery where State = 'Waiting' and NextTryAt <= @now",
            r => r.GetInt32(0), ct, new SqlParameter("@now", now));

    /// <summary>
    /// The number of the settings of every company (010 C-08). It waits for a change that is being saved now, so an answer
    /// never misses a change that has started already.
    /// </summary>
    public Task<IReadOnlyList<CompanyVersionRow>> SettingVersionsAsync(string store, CancellationToken ct) =>
        ReadAsync(
            store, nameof(SettingVersionsAsync),
            "set lock_timeout 2000; select TenantId, Version from cfg.ConfigVersion with (readcommittedlock)",
            r => new CompanyVersionRow(r.GetInt32(0), r.GetInt64(1)), ct);

    /// <summary>The own values of every company, to show the effect of a change on all of them (010 C-03, C-12).</summary>
    public Task<IReadOnlyList<CompanyValueRow>> SettingValuesAsync(string store, CancellationToken ct) =>
        ReadAsync(
            store, nameof(SettingValuesAsync),
            "select TenantId, Id, [Key], Level, ScopeId, Value, IsLocked, EffectiveFrom, ChangeId, IsRangeException from cfg.SettingValue where CancelledAt is null",
            r => new CompanyValueRow(
                r.GetInt32(0), new RecordId(r.GetInt64(1)), r.GetString(2), r.GetString(3), r.GetString(4), Text(r, 5), r.GetBoolean(6), Utc(r, 7), new RecordId(r.GetInt64(8)),
                r.GetBoolean(9)),
            ct);

    /// <summary>The items that companies added to a list.</summary>
    public Task<IReadOnlyList<CompanyItemRow>> OptionItemsAsync(string store, CancellationToken ct) =>
        ReadAsync(
            store, nameof(OptionItemsAsync),
            "select TenantId, Id, ListKey, Level, ScopeId, Code, NameAr, NameEn, cast(Fields as nvarchar(max)) from cfg.OptionItem",
            r => new CompanyItemRow(
                r.GetInt32(0), new RecordId(r.GetInt64(1)), r.GetString(2), r.GetString(3), r.GetString(4), r.GetString(5), r.GetString(6), r.GetString(7), r.GetString(8)),
            ct);

    /// <summary>What companies say about the items of a list.</summary>
    public Task<IReadOnlyList<CompanyItemStateRow>> OptionStatesAsync(string store, CancellationToken ct) =>
        ReadAsync(
            store, nameof(OptionStatesAsync),
            """
            select TenantId, Id, ItemId, Level, ScopeId, State, SortOrder, NameAr, NameEn, IsLocked, EffectiveFrom, ChangeId
            from cfg.OptionState where CancelledAt is null
            """,
            r => new CompanyItemStateRow(
                r.GetInt32(0), new RecordId(r.GetInt64(1)), new RecordId(r.GetInt64(2)), r.GetString(3), r.GetString(4), Text(r, 5),
                r.IsDBNull(6) ? null : r.GetInt32(6), Text(r, 7), Text(r, 8), r.GetBoolean(9), Utc(r, 10), new RecordId(r.GetInt64(11))),
            ct);

    private static string? Text(DbDataReader row, int column) => row.IsDBNull(column) ? null : row.GetString(column);

    private static DateTime Utc(DbDataReader row, int column) => DateTime.SpecifyKind(row.GetDateTime(column), DateTimeKind.Utc);

    private async Task<IReadOnlyList<T>> ReadAsync<T>(
        string store, string name, string sql, Func<DbDataReader, T> map, CancellationToken ct, params SqlParameter[] values)
    {
        if (!settings.Value.Reader.TryGetValue(store, out var connection))
        {
            throw new InvalidOperationException($"No reader connection is set for the company store '{store}'.");
        }

        await using var db = new SqlConnection(connection);
        await db.OpenAsync(ct);
        await using var command = db.CreateCommand();
#pragma warning disable CA2100 // The text is a constant of this class.
        command.CommandText = sql;
#pragma warning restore CA2100
        command.Parameters.AddRange(values);
        var rows = new List<T>();
        await using (var reader = await command.ExecuteReaderAsync(ct))
        {
            while (await reader.ReadAsync(ct))
            {
                rows.Add(map(reader));
            }
        }

        LogUse(log, name, store, rows.Count);
        return rows;
    }

    [LoggerMessage(LogLevel.Information, "Cross-company query {Name} on {Store} gave {Count} rows")]
    private static partial void LogUse(ILogger log, string name, string store, int count);
}
