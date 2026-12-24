using System.Text.Json;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Erp.Workspace.Contracts;
using Erp.Workspace.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Erp.Workspace.Lists;

/// <summary>A filter in the body has the same name as in the address. Its value is one text or a list of texts.</summary>
public sealed record SavedViewInput(string? Name, bool? Shared, IReadOnlyDictionary<string, JsonElement>? Filters, IReadOnlyList<string>? Columns, string? Sort);

public sealed record SavedViewPage(
    RecordId Id, string Name, bool Shared, bool CanChange, IReadOnlyDictionary<string, IReadOnlyList<string>> Filters, IReadOnlyList<string>? Columns, string? Sort);

public sealed record SavedViewContent(string Name, bool Shared, IReadOnlyDictionary<string, IReadOnlyList<string>> Filters, IReadOnlyList<string>? Columns, string? Sort);

/// <summary>A person sees their own views and the shared ones. <see cref="ListService"/> checks the list first.</summary>
public sealed class SavedViews(WorkspaceContext db, CallContext call, IPermissions can, IRecordIdMaker ids)
{
    /// <summary>To share a view with everyone, and to change what others shared.</summary>
    public const string Share = "saved_view.share";

    private const int MaxColumns = 200;

    private RecordId Me => call.SignedIn.UserId;

    public async Task<IReadOnlyList<SavedViewPage>> ListAsync(string listKey, CancellationToken ct)
    {
        var rows = await Mine(listKey).AsNoTracking().OrderBy(v => v.Name).ThenBy(v => v.Id).ToListAsync(ct);
        var canShare = await can.CanAsync(Share, ct);
        return [.. rows.Select(v => Page(v, canShare))];
    }

    public async Task<SavedViewPage> FindAsync(string listKey, RecordId id, CancellationToken ct) =>
        await Mine(listKey).AsNoTracking().SingleOrDefaultAsync(v => v.Id == id, ct) is { } view
            ? Page(view, canShare: false)
            : throw new DomainException(ErrorCode.NotFound);

    public static SavedViewContent Read(SavedViewInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var name = input.Name?.Trim() ?? "";
        if (name.Length is 0 or > WorkspaceContext.MaxViewName)
        {
            throw Wrong("name", name.Length == 0 ? "value_needed" : $"max_length:{WorkspaceContext.MaxViewName}");
        }

        if (input.Columns is { Count: > MaxColumns })
        {
            throw Wrong("columns", $"max_values:{MaxColumns}");
        }

        return new SavedViewContent(
            name, input.Shared ?? false, (input.Filters ?? new Dictionary<string, JsonElement>()).ToDictionary(f => f.Key, f => (IReadOnlyList<string>)Texts(f.Key, f.Value)),
            input.Columns?.Distinct().ToList(), string.IsNullOrEmpty(input.Sort) ? null : input.Sort);
    }

    public async Task<SavedViewPage> SaveAsync(string listKey, RecordId? id, SavedViewContent content, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(content);
        var canShare = await can.CanAsync(Share, ct);
        SavedView view;
        if (id is { } old)
        {
            view = await ToChangeAsync(listKey, old, canShare, ct);
        }
        else
        {
            view = new SavedView { Id = ids.Next(), ListKey = listKey, OwnerId = Me, Name = content.Name, Filters = "{}" };
            db.Views.Add(view);
        }

        if (content.Shared && !view.IsShared && !canShare)
        {
            throw new DomainException(ErrorCode.NotAllowed);
        }

        (view.Name, view.IsShared, view.Sort) = (content.Name, content.Shared, content.Sort);
        view.Filters = JsonSerializer.Serialize(content.Filters);
        view.Columns = content.Columns is null ? null : JsonSerializer.Serialize(content.Columns);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new DomainException(ListErrors.NameUsed);
        }

        return Page(view, canShare);
    }

    public async Task DeleteAsync(string listKey, RecordId id, CancellationToken ct)
    {
        db.Views.Remove(await ToChangeAsync(listKey, id, await can.CanAsync(Share, ct), ct));
        await db.SaveChangesAsync(ct);
    }

    private IQueryable<SavedView> Mine(string listKey) => db.Views.Where(v => v.ListKey == listKey && (v.IsShared || v.OwnerId == Me));

    /// <summary>A view that the person cannot see is «not there». One that they see and may not change is «not allowed».</summary>
    private async Task<SavedView> ToChangeAsync(string listKey, RecordId id, bool canShare, CancellationToken ct)
    {
        var view = await Mine(listKey).SingleOrDefaultAsync(v => v.Id == id, ct) ?? throw new DomainException(ErrorCode.NotFound);
        return view.OwnerId == Me || canShare ? view : throw new DomainException(ErrorCode.NotAllowed);
    }

    private SavedViewPage Page(SavedView view, bool canShare) => new(
        view.Id, view.Name, view.IsShared, view.OwnerId == Me || canShare,
        JsonSerializer.Deserialize<Dictionary<string, List<string>>>(view.Filters)!.ToDictionary(f => f.Key, f => (IReadOnlyList<string>)f.Value),
        view.Columns is null ? null : JsonSerializer.Deserialize<List<string>>(view.Columns), view.Sort);

    private static List<string> Texts(string name, JsonElement value) => value.ValueKind == JsonValueKind.Array ? [.. value.EnumerateArray().Select(v => Text(name, v))] : [Text(name, value)];

    private static string Text(string name, JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString()!,
        JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => value.GetRawText(),
        _ => throw Wrong(name, "not_valid"),
    };

    private static DomainException Wrong(string field, string code) => new(ErrorCode.NotValid, fields: new Dictionary<string, string> { [field] = code });
}
