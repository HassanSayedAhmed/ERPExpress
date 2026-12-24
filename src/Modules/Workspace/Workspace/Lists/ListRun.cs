using System.Buffers.Text;
using System.Globalization;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Erp.Workspace.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Erp.Workspace.Lists;

/// <summary>A list without the type of its rows, for the shared endpoints.</summary>
internal abstract class ListRun
{
    public static ListRun For(IListSource source) => (ListRun)Activator.CreateInstance(typeof(ListRun<>).MakeGenericType(source.RowType), source)!;

    public abstract string Key { get; }
    public abstract Kernel.Values.Text2 Name { get; }
    public abstract string Permission { get; }
    public abstract IReadOnlyList<BulkAction> Actions { get; }

    /// <summary>The columns that this list may show. The field rules of roles join here (T078).</summary>
    public abstract IReadOnlyDictionary<string, ListColumnRules> Columns { get; }

    /// <summary>Refuses a filter or an order that is wrong, before a view is saved.</summary>
    public abstract void Check(ListQuery query, ListRules rules);

    /// <summary>The cells of each row, in the order of <paramref name="columns"/>. One row more than <paramref name="max"/> says that there are too many.</summary>
    public abstract Task<List<object?[]>> CellsAsync(ListQuery query, ListRules rules, IReadOnlyList<ListColumnRules> columns, int max, CancellationToken ct);

    /// <summary>Which of these records are in the list of this person.</summary>
    public abstract Task<HashSet<RecordId>> SeenAsync(IReadOnlyCollection<RecordId> ids, CancellationToken ct);
}

/// <summary>What a query needs from outside: the time zone of the company and the limits.</summary>
internal sealed record ListRules(TimeZoneInfo Zone, ListSettings Limits);

internal sealed class ListRun<T> : ListRun where T : class
{
    private const int MaxSearch = 100;

    private static readonly Expression Null = Expression.Constant(null);

    private readonly ListSource<T> _source;
    private readonly Expression<Func<T, RecordId>> _id;

    /// <summary>The one row that all parts of a query share.</summary>
    private readonly ParameterExpression _row;

    public ListRun(ListSource<T> source)
    {
        _source = source;
        // Read once: each read of the property makes a new expression, with a row of its own.
        _id = source.Id;
        _row = _id.Parameters[0];
        Columns = source.Columns.Select(c => new ListColumnRules(c)).Where(c => !c.IsPersonal).ToDictionary(c => c.Column.Key, StringComparer.Ordinal);
    }

    public override string Key => _source.Key;
    public override Kernel.Values.Text2 Name => _source.Name;
    public override string Permission => _source.Permission;
    public override IReadOnlyList<BulkAction> Actions => _source.Actions;

    public override IReadOnlyDictionary<string, ListColumnRules> Columns { get; }

    public async Task<ListPage<T>> PageAsync(ListQuery query, ListRules rules, CancellationToken ct)
    {
        var size = Math.Clamp(query.Limit ?? rules.Limits.PageSize, 1, rules.Limits.MaxPageSize);
        var rows = Filter(query, rules);
        var (sort, down) = Order(query.Sort);
        int? total = query.Cursor is null ? await rows.CountAsync(ct) : null;
        if (query.Cursor is not null)
        {
            rows = rows.Where(After(query.Cursor, query.Sort, sort, down));
        }

        // One more than the page says if there is a next one.
        var items = await InOrder(rows, sort, down).Take(size + 1).ToListAsync(ct);
        if (items.Count <= size)
        {
            return new ListPage<T>(items, null, total);
        }

        items.RemoveAt(size);
        return new ListPage<T>(items, Cursor(items[^1], query.Sort, sort), total);
    }

    public override void Check(ListQuery query, ListRules rules)
    {
        Filter(query, rules);
        Order(query.Sort);
    }

    public override async Task<List<object?[]>> CellsAsync(ListQuery query, ListRules rules, IReadOnlyList<ListColumnRules> columns, int max, CancellationToken ct)
    {
        var (sort, down) = Order(query.Sort);
        var cells = Expression.NewArrayInit(typeof(object), columns.Select(c => Expression.Convert(Value(c), typeof(object))));
        return await InOrder(Filter(query, rules), sort, down).Take(max + 1).Select(Expression.Lambda<Func<T, object?[]>>(cells, _row)).ToListAsync(ct);
    }

    public override async Task<HashSet<RecordId>> SeenAsync(IReadOnlyCollection<RecordId> ids, CancellationToken ct) =>
        [.. await _source.Rows().AsNoTracking().Select(_id).Where(id => ids.Contains(id)).ToListAsync(ct)];

    private IQueryable<T> Filter(ListQuery query, ListRules rules)
    {
        var rows = _source.Rows().AsNoTracking();
        foreach (var (name, values) in query.Filters)
        {
            rows = rows.Where(Lambda(OneFilter(name, values, rules)));
        }

        if (query.Search?.Trim() is { Length: > 0 } search)
        {
            var places = Columns.Values.Where(c => c.Column.InSearch && c.Kind == ColumnKind.Text).ToList();
            if (search.Length > MaxSearch || places.Count == 0)
            {
                throw Wrong("q", places.Count == 0 ? "no_search_here" : $"max_length:{MaxSearch}");
            }

            var contains = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
            rows = rows.Where(Lambda(places.Select(p => (Expression)Expression.Call(Value(p), contains, Parameter(search, typeof(string)))).Aggregate(Expression.OrElse)));
        }

        return rows;
    }

    private Expression OneFilter(string name, IReadOnlyList<string> values, ListRules rules)
    {
        var dot = name.LastIndexOf('.');
        // A key can have a dot itself, such as a custom field.
        var (key, how) = Columns.ContainsKey(name) || dot < 0 ? (name, "in") : (name[..dot], name[(dot + 1)..]);
        if (!Columns.TryGetValue(key, out var column))
        {
            throw Wrong(name, "unknown_filter");
        }

        if (how is "empty" or "filled")
        {
            var nothing = Nothing(column);
            return values is ["" or "true"] ? how == "empty" ? nothing : Expression.Not(nothing) : throw Wrong(name, "no_value_needed");
        }

        if (values.Count == 0 || values.Count > rules.Limits.MaxFilterValues)
        {
            throw Wrong(name, values.Count == 0 ? "value_needed" : $"max_values:{rules.Limits.MaxFilterValues}");
        }

        return how switch
        {
            "in" => values.Select(v => Is(column, name, v, rules)).Aggregate(Expression.OrElse),
            "ne" => Expression.Not(values.Select(v => Is(column, name, v, rules)).Aggregate(Expression.OrElse)),
            "gt" or "gte" or "lt" or "lte" when column.CanSort && column.Kind != ColumnKind.Text && values.Count == 1 => Compare(column, name, how, values[0], rules),
            _ => throw Wrong(name, "unknown_filter"),
        };
    }

    private BinaryExpression Is(ListColumnRules column, string name, string text, ListRules rules)
    {
        if (column.Kind == ColumnKind.Time && ListColumnRules.ReadDay(text) is DateOnly day)
        {
            var (from, to) = Day(day, rules);
            return Expression.AndAlso(Step(column, ExpressionType.GreaterThanOrEqual, from), Step(column, ExpressionType.LessThan, to));
        }

        return Step(column, ExpressionType.Equal, column.Read(text) ?? throw Wrong(name, "not_valid"));
    }

    private BinaryExpression Compare(ListColumnRules column, string name, string how, string text, ListRules rules)
    {
        if (column.Kind == ColumnKind.Time && ListColumnRules.ReadDay(text) is DateOnly day)
        {
            // A day is the whole day of the company: «lte» holds until its end, and «gt» starts after it.
            var (from, to) = Day(day, rules);
            return how switch
            {
                "gte" => Step(column, ExpressionType.GreaterThanOrEqual, from),
                "gt" => Step(column, ExpressionType.GreaterThanOrEqual, to),
                "lt" => Step(column, ExpressionType.LessThan, from),
                _ => Step(column, ExpressionType.LessThan, to),
            };
        }

        var step = how switch
        {
            "gte" => ExpressionType.GreaterThanOrEqual,
            "gt" => ExpressionType.GreaterThan,
            "lt" => ExpressionType.LessThan,
            _ => ExpressionType.LessThanOrEqual,
        };
        return Step(column, step, column.Read(text) ?? throw Wrong(name, "not_valid"));
    }

    private static (DateTime From, DateTime To) Day(DateOnly day, ListRules rules)
    {
        DateTime Start(DateOnly d)
        {
            var local = d.ToDateTime(TimeOnly.MinValue);
            // Egypt moves its clock at midnight, so some days start at 01:00.
            while (rules.Zone.IsInvalidTime(local))
            {
                local = local.AddMinutes(30);
            }

            return TimeZoneInfo.ConvertTimeToUtc(local, rules.Zone);
        }

        return day == DateOnly.MaxValue ? throw Wrong("date", "not_valid") : (Start(day), Start(day.AddDays(1)));
    }

    private (ListColumnRules? Column, bool Down) Order(string? sort)
    {
        if (string.IsNullOrEmpty(sort))
        {
            return (null, true);
        }

        var down = sort.StartsWith('-');
        return Columns.TryGetValue(down ? sort[1..] : sort, out var column) && column.CanSort ? (column, down) : throw Wrong("sort", "unknown_column");
    }

    /// <summary>The id comes last, so rows with the same value always have the same order.</summary>
    private IQueryable<T> InOrder(IQueryable<T> rows, ListColumnRules? sort, bool down)
    {
        if (sort is null)
        {
            return down ? rows.OrderByDescending(_id) : rows.OrderBy(_id);
        }

        var by = Expression.Lambda(Value(sort), _row);
        var ordered = (IOrderedQueryable<T>)rows.Provider.CreateQuery<T>(Expression.Call(
            typeof(Queryable), down ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy), [typeof(T), by.ReturnType], rows.Expression, Expression.Quote(by)));
        return down ? ordered.ThenByDescending(_id) : ordered.ThenBy(_id);
    }

    /// <summary>
    /// The rows after the last one of the page before. New rows do not move the pages, and a late page is as fast as the first.
    /// The database puts empty values first, or last when the order is down.
    /// </summary>
    private Expression<Func<T, bool>> After(string cursor, string? sortText, ListColumnRules? sort, bool down)
    {
        var (savedSort, text, id) = Open(cursor);
        if (savedSort != (sortText ?? ""))
        {
            throw Wrong("cursor", "other_sort");
        }

        var step = down ? ExpressionType.LessThan : ExpressionType.GreaterThan;
        Expression later = Expression.MakeBinary(step, _id.Body, Parameter(id, typeof(RecordId)));
        if (sort is null)
        {
            return Lambda(later);
        }

        var nothing = Nothing(sort);
        if (text is null)
        {
            var sameAndLater = Expression.AndAlso(nothing, later);
            return Lambda(down ? sameAndLater : Expression.OrElse(sameAndLater, Expression.Not(nothing)));
        }

        var value = sort.Read(text) ?? throw Wrong("cursor", "not_valid");
        var passed = Expression.OrElse(Step(sort, step, value), Expression.AndAlso(Step(sort, ExpressionType.Equal, value), later));
        return Lambda(down ? Expression.OrElse(passed, nothing) : passed);
    }

    private string Cursor(T last, string? sortText, ListColumnRules? sort)
    {
        var value = sort is null ? null : Expression.Lambda(Expression.Convert(Value(sort), typeof(object)), _row).Compile().DynamicInvoke(last);
        var text = value switch
        {
            DateTime time => time.ToString("O", CultureInfo.InvariantCulture),
            DateOnly day => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture),
        };
        var id = _id.Compile()(last);
        return Base64Url.EncodeToString(JsonSerializer.SerializeToUtf8Bytes(new[] { sortText ?? "", value is null ? null : text, id.ToString() }));
    }

    private static (string Sort, string? Value, RecordId Id) Open(string cursor)
    {
        try
        {
            return JsonSerializer.Deserialize<string?[]>(Base64Url.DecodeFromChars(cursor)) is [{ } sort, var value, { } id] && RecordId.TryParse(id, null, out var found)
                ? (sort, value, found)
                : throw Wrong("cursor", "not_valid");
        }
        catch (Exception e) when (e is FormatException or JsonException)
        {
            throw Wrong("cursor", "not_valid");
        }
    }

    private BinaryExpression Step(ListColumnRules column, ExpressionType step, object value)
    {
        var left = Value(column);
        var right = Parameter(value, left.Type);
        return column.Kind == ColumnKind.Text && step != ExpressionType.Equal
            ? Expression.MakeBinary(step, Expression.Call(typeof(string), nameof(string.Compare), null, left, right), Expression.Constant(0))
            : Expression.MakeBinary(step, left, right);
    }

    private Expression Nothing(ListColumnRules column)
    {
        var value = Value(column);
        return value.Type.IsValueType && Nullable.GetUnderlyingType(value.Type) is null ? Expression.Constant(false) : Expression.Equal(value, Expression.Convert(Null, value.Type));
    }

    /// <summary>The value of the column, read from the one row that all parts of the query share.</summary>
    private Expression Value(ListColumnRules column) => new Swap(column.Column.Value.Parameters[0], _row).Visit(column.Column.Value.Body);

    /// <summary>A value from a person goes to the database as a parameter, never as text of the query.</summary>
    private static MemberExpression Parameter(object value, Type type)
    {
        var holder = Activator.CreateInstance(typeof(ListValue<>).MakeGenericType(type), value)!;
        return Expression.Property(Expression.Constant(holder), nameof(ListValue<object>.Value));
    }

    private Expression<Func<T, bool>> Lambda(Expression body) => Expression.Lambda<Func<T, bool>>(body, _row);

    private static DomainException Wrong(string field, string code) => new(ErrorCode.NotValid, fields: new Dictionary<string, string> { [field] = code });

    private sealed class Swap(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
    }
}

/// <summary>Holds a value for a query. EF makes a parameter from the property.</summary>
internal sealed class ListValue<TValue>(TValue value)
{
    public TValue Value { get; } = value;
}
