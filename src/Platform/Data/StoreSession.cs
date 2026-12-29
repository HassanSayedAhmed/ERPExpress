using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Erp.Platform.Data;

/// <summary>
/// One connection and one transaction for all the modules of a scope (T-07).
/// A module never opens its own.
/// </summary>
public abstract class StoreSession(StoreGuard guard) : IAsyncDisposable, IDisposable
{
    private readonly List<StoreContext> _contexts = [];
    private SqlConnection? _connection;
    private SqlTransaction? _transaction;

    public SqlConnection Connection => _connection ??= new SqlConnection(ConnectionString);

    public SqlTransaction? Transaction => _transaction;

    public bool InTransaction => _transaction is not null;

    protected abstract string ConnectionString { get; }

    protected abstract string Name { get; }

    /// <summary>Opens the connection once, and keeps it until the scope ends.</summary>
    public async Task OpenAsync(CancellationToken ct = default)
    {
        if (Connection.State == ConnectionState.Open)
        {
            return;
        }

        await Connection.OpenAsync(ct);
        await PrepareAsync(Connection, ct);
    }

    /// <summary>
    /// Gives the connection back before the scope ends, for a call that lives for hours. The next question opens it again.
    /// </summary>
    public Task CloseAsync() => _transaction is not null
        ? throw new InvalidOperationException("The transaction is still open.")
        : _connection?.CloseAsync() ?? Task.CompletedTask;

    /// <summary>Everything inside succeeds or fails together. A call inside another one joins it.</summary>
    public async Task InTransactionAsync(Func<CancellationToken, Task> work, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(work);
        if (_transaction is not null)
        {
            await work(ct);
            return;
        }

        await OpenAsync(ct);
        using var turn = guard.Enter(Name);
        await using var transaction = (SqlTransaction)await Connection.BeginTransactionAsync(ct);
        _transaction = transaction;
        try
        {
            foreach (var context in _contexts)
            {
                await context.Database.UseTransactionAsync(transaction, ct);
            }

            await work(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            // Nothing of this change may stay in memory as if it was saved.
            foreach (var context in _contexts)
            {
                context.ChangeTracker.Clear();
            }

            throw;
        }
        finally
        {
            _transaction = null;
            foreach (var context in _contexts)
            {
                await context.Database.UseTransactionAsync(null, CancellationToken.None);
            }
        }
    }

    /// <summary>A command on this connection and in this transaction, for the few places that need SQL.</summary>
    public async Task<SqlCommand> CommandAsync(string sql, CancellationToken ct = default)
    {
        await OpenAsync(ct);
        var command = Connection.CreateCommand();
#pragma warning disable CA2100 // Callers give a constant. Values go in parameters.
        command.CommandText = sql;
#pragma warning restore CA2100
        command.Transaction = _transaction;
        return command;
    }

    internal void Join(StoreContext context)
    {
        _contexts.Add(context);
        if (_transaction is not null)
        {
            context.Database.UseTransaction(_transaction);
        }
    }

    /// <summary>The company store puts the company id on the connection here.</summary>
    protected virtual Task PrepareAsync(SqlConnection connection, CancellationToken ct) => Task.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }

    public void Dispose()
    {
        _connection?.Dispose();
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Refuses one unit of work that changes both stores (T-04). A company in its own database cannot do it,
/// so nobody may. Work that needs both runs in steps that can be repeated.
/// </summary>
public sealed class StoreGuard
{
    private string? _open;

    internal IDisposable Enter(string store)
    {
        if (_open is not null && _open != store)
        {
            throw new InvalidOperationException($"A change of the {store} store cannot run inside a change of the {_open} store (T-04).");
        }

        _open = store;
        return new Turn(this);
    }

    private sealed class Turn(StoreGuard guard) : IDisposable
    {
        public void Dispose() => guard._open = null;
    }
}
