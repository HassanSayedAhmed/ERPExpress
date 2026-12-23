using System.Text.Json;
using Erp.Customization.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;

namespace Erp.Customization.Items;

public sealed class ItemStore(CustomizationContext db, IEnumerable<IConfigItemType> types, CallContext call, IClock clock, IRecordIdMaker ids) : IConfigItems
{
    private readonly Dictionary<string, IConfigItemType> _types = types.ToDictionary(t => t.Type, StringComparer.Ordinal);

    public async Task<IReadOnlyList<ConfigItemInfo>> ListAsync(string type, bool withArchived = false, CancellationToken ct = default)
    {
        Known(type);
        var rows = await db.Items.AsNoTracking()
            .Where(i => i.Type == type && (withArchived || i.State == ItemState.Active))
            .Join(db.Versions.AsNoTracking(), i => i.CurrentVersionId, v => v.Id, (i, v) => new { i, v })
            .OrderBy(x => x.i.Key)
            .ToListAsync(ct);
        return [.. rows.Select(r => Info(r.i, r.v))];
    }

    public async Task<ConfigItemInfo?> FindAsync(string type, string key, DateTime? at = null, CancellationToken ct = default)
    {
        Known(type);
        var moment = at ?? clock.UtcNow;
        var row = await db.Items.AsNoTracking().Where(i => i.Type == type && i.Key == key)
            .Join(db.Versions.AsNoTracking(), i => i.Id, v => v.ItemId, (i, v) => new { i, v })
            .Where(x => x.v.State == VersionState.Published && x.v.EffectiveFrom <= moment)
            .OrderByDescending(x => x.v.VersionNo)
            .FirstOrDefaultAsync(ct);
        return row is null ? null : Info(row.i, row.v);
    }

    public async Task<ConfigItemInfo?> FindDraftAsync(string type, string key, CancellationToken ct = default)
    {
        Known(type);
        var row = await db.Items.AsNoTracking().Where(i => i.Type == type && i.Key == key)
            .Join(db.Versions.AsNoTracking(), i => i.Id, v => v.ItemId, (i, v) => new { i, v })
            .SingleOrDefaultAsync(x => x.v.State == VersionState.Draft, ct);
        return row is null ? null : Info(row.i, row.v);
    }

    public async Task<ConfigItemInfo> SaveDraftAsync(string type, string key, JsonElement body, string? rowVersion, CancellationToken ct = default)
    {
        await CheckAsync(type, key, body, ct);
        ConfigItemInfo? saved = null;
        await db.Session.InTransactionAsync(
            async inner =>
            {
                var (item, draft) = await OpenAsync(type, key, inner);
                var (text, hash) = PlainJson.From(body);
                if (draft is null)
                {
                    draft = await NewVersionAsync(item, text, hash, inner);
                }
                else
                {
                    if (rowVersion is null || !Convert.ToBase64String(draft.RowVersion).Equals(rowVersion, StringComparison.Ordinal))
                    {
                        throw new DomainException(ErrorCode.ChangedByOther) { ChangedAt = draft.ChangedAt, ChangedByUserId = draft.ChangedBy?.Value };
                    }

                    (draft.Body, draft.BodyHash) = (text, hash);
                }

                await db.SaveChangesAsync(inner);
                saved = Info(item, draft);
            },
            ct);
        return saved!;
    }

    public async Task<ConfigItemInfo> PublishAsync(string type, string key, string reason, CancellationToken ct = default)
    {
        SetReason(reason);
        ConfigItemInfo? saved = null;
        await db.Session.InTransactionAsync(
            async inner =>
            {
                var (item, draft) = await OpenAsync(type, key, inner);
                if (draft is null)
                {
                    throw new DomainException(ErrorCode.NotFound);
                }

                // Again, because the company can have changed since the draft was saved.
                using var body = JsonDocument.Parse(draft.Body);
                await CheckAsync(type, key, body.RootElement, inner);
                saved = await StartAsync(item, draft, reason, null, inner);
            },
            ct);
        return saved!;
    }

    public async Task<ConfigItemInfo> ApplyAsync(string type, string key, JsonElement body, string reason, RecordId? packageId = null, CancellationToken ct = default)
    {
        SetReason(reason);
        await CheckAsync(type, key, body, ct);
        ConfigItemInfo? saved = null;
        await db.Session.InTransactionAsync(
            async inner =>
            {
                var (item, draft) = await OpenAsync(type, key, inner);
                var (text, hash) = PlainJson.From(body);
                if (draft is null)
                {
                    draft = await NewVersionAsync(item, text, hash, inner);
                }
                else
                {
                    (draft.Body, draft.BodyHash) = (text, hash);
                }

                saved = await StartAsync(item, draft, reason, packageId, inner);
            },
            ct);
        return saved!;
    }

    public async Task ArchiveAsync(string type, string key, string reason, CancellationToken ct = default)
    {
        Known(type);
        SetReason(reason);
        var item = await db.Items.SingleOrDefaultAsync(i => i.Type == type && i.Key == key, ct) ?? throw new DomainException(ErrorCode.NotFound);
        item.State = ItemState.Archived;
        await db.SaveChangesAsync(ct);
    }

    private async Task<(ConfigItem Item, ConfigItemVersion? Draft)> OpenAsync(string type, string key, CancellationToken ct)
    {
        var item = await db.Items.SingleOrDefaultAsync(i => i.Type == type && i.Key == key, ct);
        if (item is null)
        {
            item = new ConfigItem { Id = ids.Next(), Type = type, Key = key };
            db.Items.Add(item);
            return (item, null);
        }

        if (item.State == ItemState.Archived)
        {
            throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { ["key"] = "archived" });
        }

        return (item, await db.Versions.SingleOrDefaultAsync(v => v.ItemId == item.Id && v.State == VersionState.Draft, ct));
    }

    private async Task<ConfigItemVersion> NewVersionAsync(ConfigItem item, string body, string hash, CancellationToken ct)
    {
        var last = await db.Versions.Where(v => v.ItemId == item.Id).MaxAsync(v => (int?)v.VersionNo, ct) ?? 0;
        var version = new ConfigItemVersion { Id = ids.Next(), ItemId = item.Id, VersionNo = last + 1, Body = body, BodyHash = hash, Author = call.Person?.UserId };
        db.Versions.Add(version);
        return version;
    }

    private async Task<ConfigItemInfo> StartAsync(ConfigItem item, ConfigItemVersion version, string reason, RecordId? packageId, CancellationToken ct)
    {
        var now = clock.UtcNow;
        version.State = VersionState.Published;
        version.PublishedAt = now;
        version.EffectiveFrom = now;
        version.Author = call.Person?.UserId;
        version.Reason = reason.Trim();
        version.PackageId = packageId;
        item.CurrentVersionId = version.Id;
        await db.SaveChangesAsync(ct);
        return Info(item, version);
    }

    private async Task CheckAsync(string type, string key, JsonElement body, CancellationToken ct)
    {
        var problems = body.ValueKind == JsonValueKind.Object
            ? await Known(type).CheckAsync(key, body, ct)
            : throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { ["body"] = "object_needed" });
        if (problems.Count > 0)
        {
            throw new DomainException(ErrorCode.NotValid, fields: problems.DistinctBy(p => p.Path).ToDictionary(p => p.Path, p => p.Message.Ar));
        }
    }

    private IConfigItemType Known(string type) => _types.GetValueOrDefault(type) ?? throw new DomainException(ErrorCode.NotFound);

    /// <summary>The audit log checks it for a phone number in the same transaction.</summary>
    private void SetReason(string reason) =>
        call.Reason = string.IsNullOrWhiteSpace(reason) ? throw new DomainException(ErrorCode.ReasonNeeded) : reason.Trim();

    private static ConfigItemInfo Info(ConfigItem item, ConfigItemVersion v)
    {
        using var body = JsonDocument.Parse(v.Body);
        return new ConfigItemInfo(
            item.Id, item.Type, item.Key, item.State == ItemState.Archived, v.Id, v.VersionNo, v.State == VersionState.Draft,
            body.RootElement.Clone(), v.BodyHash, v.PublishedAt, v.Author, v.Reason, Convert.ToBase64String(v.RowVersion));
    }
}
