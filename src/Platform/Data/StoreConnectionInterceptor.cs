using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Erp.Platform.Data;

/// <summary>
/// EF opens and closes a connection around each query. This gives that work to the session:
/// it opens once, with the company id already on it, and stays open until the scope ends.
/// </summary>
internal sealed class StoreConnectionInterceptor(StoreSession session) : DbConnectionInterceptor
{
    public override InterceptionResult ConnectionOpening(DbConnection connection, ConnectionEventData eventData, InterceptionResult result) =>
        throw new NotSupportedException("Use the async form: the database is never called on a blocked thread.");

    public override async ValueTask<InterceptionResult> ConnectionOpeningAsync(
        DbConnection connection, ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
    {
        await session.OpenAsync(cancellationToken);
        return InterceptionResult.Suppress();
    }

    public override InterceptionResult ConnectionClosing(DbConnection connection, ConnectionEventData eventData, InterceptionResult result) =>
        InterceptionResult.Suppress();

    public override ValueTask<InterceptionResult> ConnectionClosingAsync(DbConnection connection, ConnectionEventData eventData, InterceptionResult result) =>
        ValueTask.FromResult(InterceptionResult.Suppress());
}
