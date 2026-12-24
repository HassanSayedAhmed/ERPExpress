using System.Globalization;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Lists;
using Microsoft.AspNetCore.Http;

namespace Erp.Platform.Http;

/// <summary>How each list looks in the API: the query is in the address, and the answer is an array with two headers.</summary>
public static class ListCalls
{
    public const string NextCursor = "X-Next-Cursor";
    public const string TotalCount = "X-Total-Count";

    /// <summary>Every name that is not one of ours is a filter, so a wrong name is refused later and never ignored.</summary>
    public static ListQuery ReadListQuery(this HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var filters = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var query = new ListQuery { Filters = filters };
        foreach (var (name, values) in request.Query)
        {
            var one = values.Count == 1 ? values[0] : null;
            switch (name)
            {
                case "q": query = query with { Search = one }; break;
                case "sort": query = query with { Sort = one }; break;
                case "cursor": query = query with { Cursor = one }; break;
                case "columns": query = query with { Columns = one?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) }; break;
                case "view": query = query with { View = RecordId.TryParse(one, null, out var view) ? view : throw Wrong(name) }; break;
                case "limit": query = query with { Limit = int.TryParse(one, NumberStyles.None, CultureInfo.InvariantCulture, out var limit) ? limit : throw Wrong(name) }; break;
                case "format": break; // Of the export.
                default: filters[name] = [.. values.Select(v => v ?? "")]; break;
            }
        }

        return query;
    }

    public static IResult ToAnswer<T>(this ListPage<T> page, HttpResponse response)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(response);
        if (page.Next is not null)
        {
            response.Headers[NextCursor] = page.Next;
        }

        if (page.Total is { } total)
        {
            response.Headers[TotalCount] = total.ToString(CultureInfo.InvariantCulture);
        }

        return TypedResults.Ok(page.Items);
    }

    private static DomainException Wrong(string name) => new(ErrorCode.NotValid, fields: new Dictionary<string, string> { [name] = "not_valid" });
}
