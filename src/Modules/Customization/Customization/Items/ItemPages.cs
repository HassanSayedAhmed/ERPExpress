using System.Text.Json;
using System.Text.Json.Serialization;
using Erp.Customization.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;

namespace Erp.Customization.Items;

public sealed record PublishedBody(int VersionNo, DateTime PublishedAt, JsonElement Body);

public sealed record DraftBody(int VersionNo, DateTime ChangedAt, JsonElement Body);

public sealed record VersionLine(int VersionNo, DateTime PublishedAt, string? Author, string? Reason);

/// <summary>An item as the screens show it (foundation-api "ConfigItem"). The last two are only on the page of one item.</summary>
public sealed record ConfigItemPage(string Type, string Key, ItemState State, PublishedBody? Published, DraftBody? Draft, string? Version)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<VersionLine>? Versions { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public int? UsedCount { get; init; }
}

/// <summary>Reads items for the screens: also drafts, archived items and old versions.</summary>
public sealed class ItemPages(CustomizationContext db, IEnumerable<IConfigItemType> types, IPersonNames names)
{
    public async Task<IReadOnlyList<ConfigItemPage>> ListAsync(string type, CancellationToken ct)
    {
        var items = await db.Items.AsNoTracking().Where(i => i.Type == type).OrderBy(i => i.Key).ToListAsync(ct);
        var versions = await db.Items.Where(i => i.Type == type)
            .Join(db.Versions.AsNoTracking(), i => i.Id, v => v.ItemId, (i, v) => new { i.CurrentVersionId, v })
            .Where(x => x.v.State == VersionState.Draft || x.v.Id == x.CurrentVersionId)
            .Select(x => x.v)
            .ToListAsync(ct);
        var byItem = versions.ToLookup(v => v.ItemId);
        return [.. items.Select(i => Page(i, byItem[i.Id].SingleOrDefault(v => v.Id == i.CurrentVersionId), byItem[i.Id].SingleOrDefault(v => v.State == VersionState.Draft)))];
    }

    /// <param name="type">The type.</param>
    /// <param name="key">The key.</param>
    /// <param name="versionNo">Shows this published version in place of the one in force.</param>
    /// <param name="ct">Stops the call.</param>
    public async Task<ConfigItemPage> FindAsync(string type, string key, int? versionNo, CancellationToken ct)
    {
        var item = await db.Items.AsNoTracking().SingleOrDefaultAsync(i => i.Type == type && i.Key == key, ct) ?? throw new DomainException(ErrorCode.NotFound);
        var lines = await db.Versions.Where(v => v.ItemId == item.Id && v.State == VersionState.Published)
            .OrderByDescending(v => v.VersionNo)
            .Select(v => new { v.VersionNo, v.PublishedAt, v.Author, v.Reason })
            .ToListAsync(ct);
        var shown = await db.Versions.AsNoTracking().SingleOrDefaultAsync(
            v => v.ItemId == item.Id && v.State == VersionState.Published && (versionNo == null ? v.Id == item.CurrentVersionId : v.VersionNo == versionNo), ct);
        if (versionNo is not null && shown is null)
        {
            throw new DomainException(ErrorCode.NotFound);
        }

        var draft = await db.Versions.AsNoTracking().SingleOrDefaultAsync(v => v.ItemId == item.Id && v.State == VersionState.Draft, ct);
        var authors = new Dictionary<RecordId, string?>();
        foreach (var author in lines.Select(l => l.Author).OfType<RecordId>().Distinct())
        {
            authors[author] = await names.FindAsync(author, ct);
        }

        // The mark of the version in force, also when an older one is shown.
        var current = draft ?? (shown?.Id == item.CurrentVersionId ? shown : await db.Versions.AsNoTracking().SingleOrDefaultAsync(v => v.Id == item.CurrentVersionId, ct));
        return Page(item, shown, draft) with
        {
            Version = current is null ? null : ItemStore.Mark(current),
            Versions = [.. lines.Select(l => new VersionLine(l.VersionNo, l.PublishedAt!.Value, l.Author is { } a ? authors[a] : null, l.Reason))],
            UsedCount = await types.Single(t => t.Type == type).UsedByAsync(key, ct),
        };
    }

    private static ConfigItemPage Page(ConfigItem item, ConfigItemVersion? shown, ConfigItemVersion? draft) => new(
        item.Type, item.Key, item.State,
        shown is null ? null : new PublishedBody(shown.VersionNo, shown.PublishedAt!.Value, Json(shown.Body)),
        draft is null ? null : new DraftBody(draft.VersionNo, draft.ChangedAt, Json(draft.Body)),
        (draft ?? shown) is { } seen ? ItemStore.Mark(seen) : null);

    private static JsonElement Json(string body)
    {
        using var json = JsonDocument.Parse(body);
        return json.RootElement.Clone();
    }
}
