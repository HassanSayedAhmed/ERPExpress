using System.Data.Common;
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
