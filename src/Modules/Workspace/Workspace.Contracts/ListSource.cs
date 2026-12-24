using System.Linq.Expressions;
using System.Text.Json;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Erp.Kernel.Values;

namespace Erp.Workspace.Contracts;

public sealed record ListOption(string Value, Text2 Name);

/// <summary>
/// One column. Its kind comes from the type of the value: text, number, date, time, yes or no, or a choice (an enum).
/// A column that reads a personal field 🔒 is left out until the customer data gate of 010 is there. Nobody has to mark it.
/// </summary>
public sealed class ListColumn
{
    internal ListColumn(string key, Text2 name, LambdaExpression value) => (Key, Name, Value) = (key, name, value);

    public string Key { get; }

    public Text2 Name { get; }

    public LambdaExpression Value { get; }

    /// <summary>The search box looks here. For text only.</summary>
    public bool InSearch { get; init; }

    /// <summary>False: a person adds it with the column chooser.</summary>
    public bool ShownAtStart { get; init; } = true;

    /// <summary>The words of a choice. An enum value is in snake_case, as in every answer of the API.</summary>
    public IReadOnlyList<ListOption> Options { get; init; } = [];
}

/// <summary>
/// A step on many records at once. The service opens a transaction for each record, so one that is refused does not stop
/// the others. The step checks the state of the record itself, so a repeat does no harm.
/// </summary>
/// <param name="Key">Such as «assign».</param>
/// <param name="Name">The words on the button.</param>
/// <param name="Permission">Such as «shipment.assign».</param>
/// <param name="RunAsync">The record, and what the person chose for all of them. A refusal is a DomainException.</param>
public sealed record BulkAction(string Key, Text2 Name, string Permission, Func<RecordId, JsonElement?, CancellationToken, Task> RunAsync);

public interface IListSource
{
    /// <summary>Such as «shipments». Saved views keep it, so it never changes.</summary>
    string Key { get; }

    Type RowType { get; }
}

/// <summary>A list that a module registers with <c>AddScoped&lt;IListSource, …&gt;</c>. It gets search, filters, order, pages, saved views, export and bulk actions.</summary>
public abstract class ListSource<T> : IListSource where T : class
{
    public abstract string Key { get; }

    public abstract Text2 Name { get; }

    /// <summary>The code of the permission. The service adds the action: «.view» or «.export».</summary>
    public abstract string Permission { get; }

    public Type RowType => typeof(T);

    /// <summary>
    /// The rows from the context of the module, so the company and the scope of the person are already in the query.
    /// When <typeparamref name="T"/> is not the entity itself, it needs the same [Personal] marks as the entity.
    /// </summary>
    public abstract IQueryable<T> Rows();

    public abstract Expression<Func<T, RecordId>> Id { get; }

    public abstract IReadOnlyList<ListColumn> Columns { get; }

    public virtual IReadOnlyList<BulkAction> Actions => [];

    protected static ListColumn Column<TValue>(
        string key, Text2 name, Expression<Func<T, TValue>> value, bool inSearch = false, bool shownAtStart = true, IReadOnlyList<ListOption>? options = null) =>
        new(key, name, value) { InSearch = inSearch, ShownAtStart = shownAtStart, Options = options ?? [] };
}

/// <summary>For the endpoint of a list in its own module. The rest has shared endpoints at /api/app/lists.</summary>
public interface ILists
{
    /// <summary>One page of the list, after the permission check. A row can hold personal fields: the module passes them through the gate.</summary>
    Task<ListPage<T>> PageAsync<T>(string listKey, ListQuery query, CancellationToken ct = default) where T : class;
}
