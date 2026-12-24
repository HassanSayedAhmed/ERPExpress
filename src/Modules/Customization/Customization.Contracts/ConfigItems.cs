using System.Text.Json;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Customization.Contracts;

/// <summary>One version of a config item: a custom field, a role, a workflow and so on (T-15).</summary>
public sealed record ConfigItemInfo(
    RecordId ItemId, string Type, string Key, bool IsArchived, RecordId VersionId, int VersionNo, bool IsDraft,
    JsonElement Body, string BodyHash, DateTime? PublishedAt, RecordId? AuthorId, string? Reason, string RowVersion);

/// <summary>What is wrong with a body, and where. The path is like «steps[0].approver».</summary>
public sealed record ItemProblem(string Path, Text2 Message);

/// <summary>One line of a difference that a person can read.</summary>
public sealed record ItemDifference(Text2 What, string? Before, string? After);

/// <summary>The store of config items. It works in the company of the call, and joins its transaction.</summary>
public interface IConfigItems
{
    /// <summary>The published version of every item of a type.</summary>
    Task<IReadOnlyList<ConfigItemInfo>> ListAsync(string type, bool withArchived = false, CancellationToken ct = default);

    /// <summary>The published version now, or the one that was in force at <paramref name="at"/>, for an old record.</summary>
    Task<ConfigItemInfo?> FindAsync(string type, string key, DateTime? at = null, CancellationToken ct = default);

    Task<ConfigItemInfo?> FindDraftAsync(string type, string key, CancellationToken ct = default);

    /// <summary>
    /// Makes or changes the one draft of an item. <paramref name="rowVersion"/> is what the person saw: the draft, or the
    /// published version when there was no draft. It is needed to change a draft.
    /// </summary>
    Task<ConfigItemInfo> SaveDraftAsync(string type, string key, JsonElement body, string? rowVersion, CancellationToken ct = default);

    /// <summary>The draft starts now. The version before it stays for old records. With <paramref name="rowVersion"/>, only the draft that the person saw.</summary>
    Task<ConfigItemInfo> PublishAsync(string type, string key, string reason, string? rowVersion = null, CancellationToken ct = default);

    /// <summary>Publishes an old version again, as a new one. Refused while there is a draft, so that nobody loses their work.</summary>
    Task<ConfigItemInfo> RestoreAsync(string type, string key, int versionNo, string reason, string? rowVersion = null, CancellationToken ct = default);

    /// <summary>Writes a body as a new published version in the transaction of the caller. For packages and starting data.</summary>
    Task<ConfigItemInfo> ApplyAsync(string type, string key, JsonElement body, string reason, RecordId? packageId = null, CancellationToken ct = default);

    /// <summary>Items are never deleted, and a key is never used again (T-16).</summary>
    Task ArchiveAsync(string type, string key, string reason, CancellationToken ct = default);
}

/// <summary>The five operations of a type (config-package §2). A type without them cannot ship.</summary>
public interface IConfigItemType
{
    /// <summary>Such as custom_field or role. Never change it: it is saved with each item.</summary>
    string Type { get; }

    Task<IReadOnlyList<ConfigItemInfo>> ListAsync(IConfigItems items, CancellationToken ct = default);

    /// <summary>The body is right in this company: links exist and needed services are on.</summary>
    Task<IReadOnlyList<ItemProblem>> CheckAsync(string key, JsonElement body, CancellationToken ct = default);

    IReadOnlyList<ItemDifference> Compare(JsonElement? before, JsonElement? after);

    Task ApplyAsync(IConfigItems items, string key, JsonElement body, string reason, RecordId packageId, CancellationToken ct = default);

    /// <summary>How many records use the item.</summary>
    Task<int> UsedByAsync(string key, CancellationToken ct = default);
}

/// <summary>The base for a type that lives in the store. Records such as a branch have their own list and apply.</summary>
public abstract class StoredItemType : IConfigItemType
{
    public abstract string Type { get; }

    public Task<IReadOnlyList<ConfigItemInfo>> ListAsync(IConfigItems items, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        return items.ListAsync(Type, withArchived: false, ct);
    }

    public abstract Task<IReadOnlyList<ItemProblem>> CheckAsync(string key, JsonElement body, CancellationToken ct = default);

    public abstract IReadOnlyList<ItemDifference> Compare(JsonElement? before, JsonElement? after);

    public Task ApplyAsync(IConfigItems items, string key, JsonElement body, string reason, RecordId packageId, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        return items.ApplyAsync(Type, key, body, reason, packageId, ct);
    }

    public abstract Task<int> UsedByAsync(string key, CancellationToken ct = default);
}
