using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Erp.Customization.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Platform.Context;

namespace Erp.TestKits;

/// <summary>The config items of every company, in memory. A change that fails later in its transaction stays here: a test about that needs the real store.</summary>
public sealed class StoredItems
{
    private readonly ConcurrentDictionary<(int TenantId, string Type, string Key), Item> _items = new();

    internal Item? Find(int tenantId, string type, string key) => _items.GetValueOrDefault((tenantId, type, key));

    internal Item Open(int tenantId, string type, string key, IRecordIdMaker ids) => _items.GetOrAdd((tenantId, type, key), _ => new Item(ids.Next()));

    internal IEnumerable<Item> Of(int tenantId, string type) =>
        _items.Where(i => i.Key.TenantId == tenantId && i.Key.Type == type).OrderBy(i => i.Key.Key, StringComparer.Ordinal).Select(i => i.Value);

    /// <summary>The versions are in order, and only the last one can be a draft.</summary>
    internal sealed class Item(RecordId id)
    {
        public RecordId Id => id;

        public bool IsArchived { get; set; }

        public List<ConfigItemInfo> Versions { get; } = [];

        public ConfigItemInfo? Draft => Versions is [.., { IsDraft: true } last] ? last : null;

        public ConfigItemInfo? Published => Versions.LastOrDefault(v => !v.IsDraft);
    }
}

/// <summary>The same rules as the real store. The tests of the kit run on both, so a rule that changes there fails here.</summary>
internal sealed partial class StandInConfigItems(StandIns all, IEnumerable<IConfigItemType> types, CallContext call) : IConfigItems
{
    private const int MaxReason = 1000;

    private int Tenant => call.Company.TenantId;

    public Task<IReadOnlyList<ConfigItemInfo>> ListAsync(string type, bool withArchived = false, CancellationToken ct = default)
    {
        Known(type);
        return Task.FromResult<IReadOnlyList<ConfigItemInfo>>(
            [.. all.Items.Of(Tenant, type).Where(i => withArchived || !i.IsArchived).Select(i => Seen(i, i.Published)).OfType<ConfigItemInfo>()]);
    }

    public Task<ConfigItemInfo?> FindAsync(string type, string key, DateTime? at = null, CancellationToken ct = default)
    {
        Known(type);
        var moment = at ?? all.Clock.UtcNow;
        var item = all.Items.Find(Tenant, type, key);
        return Task.FromResult(Seen(item, item?.Versions.LastOrDefault(v => !v.IsDraft && v.PublishedAt <= moment)));
    }

    public Task<ConfigItemInfo?> FindDraftAsync(string type, string key, CancellationToken ct = default)
    {
        Known(type);
        var item = all.Items.Find(Tenant, type, key);
        return Task.FromResult(Seen(item, item?.Draft));
    }

    public async Task<ConfigItemInfo> SaveDraftAsync(string type, string key, JsonElement body, string? rowVersion, CancellationToken ct = default)
    {
        await CheckAsync(type, key, body, ct);
        var found = Open(type, key);
        CheckSeen(found, found?.Draft is null ? rowVersion : rowVersion ?? "");
        CanSave();
        return Write(found ?? all.Items.Open(Tenant, type, key, all.Ids), type, key, body);
    }

    public async Task<ConfigItemInfo> PublishAsync(string type, string key, string reason, string? rowVersion = null, CancellationToken ct = default)
    {
        SetReason(reason);
        var item = Open(type, key);
        var draft = item?.Draft ?? throw new DomainException(ErrorCode.NotFound);
        CheckSeen(item, rowVersion);
        await CheckAsync(type, key, draft.Body, ct);
        return Start(item!);
    }

    public async Task<ConfigItemInfo> RestoreAsync(string type, string key, int versionNo, string reason, string? rowVersion = null, CancellationToken ct = default)
    {
        SetReason(reason);
        var item = Open(type, key);
        var old = item?.Versions.SingleOrDefault(v => v.VersionNo == versionNo && !v.IsDraft) ?? throw new DomainException(ErrorCode.NotFound);
        if (item!.Draft is not null)
        {
            throw Wrong("restoresVersionNo", "draft_exists");
        }

        CheckSeen(item, rowVersion);
        await CheckAsync(type, key, old.Body, ct);
        CanSave();
        Write(item, type, key, old.Body);
        return Start(item);
    }

    public async Task<ConfigItemInfo> ApplyAsync(string type, string key, JsonElement body, string reason, RecordId? packageId = null, CancellationToken ct = default)
    {
        SetReason(reason);
        await CheckAsync(type, key, body, ct);
        var item = Open(type, key);
        CanSave();
        item ??= all.Items.Open(Tenant, type, key, all.Ids);
        Write(item, type, key, body);
        return Start(item);
    }

    public Task ArchiveAsync(string type, string key, string reason, CancellationToken ct = default)
    {
        Known(type);
        SetReason(reason);
        var item = all.Items.Find(Tenant, type, key) ?? throw new DomainException(ErrorCode.NotFound);
        CanSave();
        item.IsArchived = true;
        return Task.CompletedTask;
    }

    private static ConfigItemInfo? Seen(StoredItems.Item? item, ConfigItemInfo? version) => version is null ? null : version with { IsArchived = item!.IsArchived };

    private StoredItems.Item? Open(string type, string key)
    {
        var item = all.Items.Find(Tenant, type, key);
        return item is { IsArchived: true } ? throw Wrong("key", "archived") : item;
    }

    /// <summary>Changes the draft, or makes the next version.</summary>
    private ConfigItemInfo Write(StoredItems.Item item, string type, string key, JsonElement body)
    {
        var (text, hash) = Plain(body);
        using var clean = JsonDocument.Parse(text);
        var draft = item.Draft ?? new ConfigItemInfo(
            item.Id, type, key, false, all.Ids.Next(), item.Versions.Count + 1, true, default, "", null, call.Person?.UserId, null, "");
        return Put(item, draft with { Body = clean.RootElement.Clone(), BodyHash = hash });
    }

    private ConfigItemInfo Start(StoredItems.Item item)
    {
        CanSave();
        return Put(item, item.Draft! with { IsDraft = false, PublishedAt = all.Clock.UtcNow, AuthorId = call.Person?.UserId, Reason = call.Reason });
    }

    /// <summary>Each save gives a new mark, as the database does.</summary>
    private ConfigItemInfo Put(StoredItems.Item item, ConfigItemInfo version)
    {
        version = version with { RowVersion = all.Ids.Next().Value.ToString("x16", CultureInfo.InvariantCulture) };
        item.Versions.RemoveAll(v => v.VersionId == version.VersionId);
        item.Versions.Add(version);
        return version;
    }

    private void CanSave()
    {
        if (call.ReadOnly)
        {
            throw new DomainException(ErrorCode.NotAllowed);
        }
    }

    private void CheckSeen(StoredItems.Item? item, string? rowVersion)
    {
        if (rowVersion is not null && (item?.Draft ?? item?.Published)?.RowVersion != rowVersion)
        {
            throw new DomainException(ErrorCode.ChangedByOther) { ChangedAt = all.Clock.UtcNow };
        }
    }

    private async Task CheckAsync(string type, string key, JsonElement body, CancellationToken ct)
    {
        if (!KeyShape().IsMatch(key))
        {
            throw Wrong("key", "letters_digits_only");
        }

        var problems = body.ValueKind == JsonValueKind.Object ? await Known(type).CheckAsync(key, body, ct) : throw Wrong("body", "object_needed");
        if (problems.Count > 0)
        {
            throw new DomainException(ErrorCode.NotValid) { FieldTexts = problems.DistinctBy(p => p.Path).ToDictionary(p => p.Path, p => p.Message) };
        }
    }

    private IConfigItemType Known(string type) => types.SingleOrDefault(t => t.Type == type) ?? throw new DomainException(ErrorCode.NotFound);

    private void SetReason(string reason)
    {
        var text = reason?.Trim() ?? "";
        call.Reason = text.Length switch
        {
            < 3 => throw new DomainException(ErrorCode.ReasonNeeded),
            > MaxReason => throw Wrong("reason", $"max_length:{MaxReason}"),
            _ => text,
        };
    }

    private static DomainException Wrong(string field, string code) => new(ErrorCode.NotValid, fields: new Dictionary<string, string> { [field] = code });

    /// <summary>Two bodies that mean the same have the same hash, whatever the order of their names.</summary>
    private static (string Text, string Hash) Plain(JsonElement body)
    {
        var text = InOrder(JsonNode.Parse(body.GetRawText()))!.ToJsonString();
        return (text, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text))));
    }

    private static JsonNode? InOrder(JsonNode? node) => node switch
    {
        JsonObject o => new JsonObject(o.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => KeyValuePair.Create(p.Key, InOrder(p.Value)))),
        JsonArray a => new JsonArray([.. a.Select(InOrder)]),
        _ => node?.DeepClone(),
    };

    [GeneratedRegex(@"\A[a-z0-9]([a-z0-9_.\-]{0,98}[a-z0-9])?\z")]
    private static partial Regex KeyShape();
}
