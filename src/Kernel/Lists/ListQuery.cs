using Erp.Kernel.Ids;

namespace Erp.Kernel.Lists;

/// <summary>
/// What a person asked of a list (FR-042): search, filters, order, a saved view, and the page.
/// The name of a filter is a column, or a column and a comparison: «state», «total.gte», «created.lt».
/// </summary>
public sealed record ListQuery
{
    public string? Search { get; init; }

    public IReadOnlyDictionary<string, IReadOnlyList<string>> Filters { get; init; } = new Dictionary<string, IReadOnlyList<string>>();

    /// <summary>A column, with «-» in front for the largest first. Without it, the newest record comes first.</summary>
    public string? Sort { get; init; }

    /// <summary>A saved view. What is also in this query wins over the view.</summary>
    public RecordId? View { get; init; }

    /// <summary>For an export: which columns, in which order.</summary>
    public IReadOnlyList<string>? Columns { get; init; }

    public string? Cursor { get; init; }

    public int? Limit { get; init; }
}

/// <summary>One page. <paramref name="Next"/> is empty on the last one. <paramref name="Total"/> is counted for the first one only.</summary>
public sealed record ListPage<T>(IReadOnlyList<T> Items, string? Next, int? Total);
