using System.Text.Json;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Data;
using Erp.Configuration.Resolution;
using Erp.Configuration.Resolution.Data;
using Erp.Configuration.Catalogue.Data;
using Erp.Configuration.Catalogue.Lists.Data;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Configuration.Changes;

public sealed record NewChange(
    RecordId Id, RecordId ActorId, ChangeActor ActorKind, string Reason, DateTime EffectiveFrom, ChangeState State, string Effect, IReadOnlyList<PlannedItem> Items)
{
    /// <summary>What a range did to companies has the same batch as the range, so they are cancelled together.</summary>
    public RecordId? BatchId { get; init; }

    /// <summary>For the platform's own record of the batch.</summary>
    public IReadOnlyList<int> BatchCompanies { get; init; } = [];

    public string ItemsJson => SettingJson.Write(Items.Select(i => i.Item)).GetRawText();
}

/// <summary>Where the rows of a change go: the platform store, or the store of its company. A change is in one of them (T-04).</summary>
public interface IChangeStore
{
    Task InTransactionAsync(Func<CancellationToken, Task> work, CancellationToken ct);

    /// <summary>
    /// Raises the number of the settings, first of all. The row stays locked until the end: the next change waits, and so does
    /// a server that asks for the number. So whatever that server reads is right for the time at which it asked.
    /// </summary>
    Task RaiseVersionAsync(CancellationToken ct);

    Task AddAsync(NewChange change, CancellationToken ct);

    Task<ISettingChange?> FindAsync(RecordId id, CancellationToken ct);

    /// <summary>Cancels the change and every row of it.</summary>
    Task CancelAsync(ISettingChange change, DateTime now, CancellationToken ct);

    /// <param name="keys">The settings.</param>
    /// <param name="options">The items of lists.</param>
    /// <param name="markets">Only these markets. Null: all of them.</param>
    /// <param name="ct">To stop.</param>
    Task<LastEdit?> LastEditAsync(IReadOnlyCollection<string> keys, IReadOnlyCollection<RecordId> options, IReadOnlyCollection<string>? markets, CancellationToken ct);
}

public sealed class PlatformChangeStore(PlatformSettingsContext db) : IChangeStore
{
    public Task InTransactionAsync(Func<CancellationToken, Task> work, CancellationToken ct) => db.Session.InTransactionAsync(work, ct);

    /// <summary>
    /// Keeps the platform's settings as they are until the end of the transaction. A change of a company does this, so that a
    /// change of its market and its own, each one right alone, cannot be saved at the same moment and be wrong together.
    /// </summary>
    public Task HoldAsync(CancellationToken ct) => db.Versions
        .FromSql($"select * from plat.ConfigVersion with (holdlock) where Scope = {SqlCode.Of(PlatformConfigVersion.OnlyScope)}").AsNoTracking().ToListAsync(ct);

    public async Task RaiseVersionAsync(CancellationToken ct)
    {
        (await VersionRows.LockAsync(db.Versions, ct)).Version++;
        await db.SaveChangesAsync(ct);
    }

    public async Task AddAsync(NewChange change, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(change);
        if (change.BatchId is { } batch)
        {
            db.Batches.Add(new ChangeBatch { Id = batch, ActorId = change.ActorId, Reason = change.Reason, EffectiveFrom = change.EffectiveFrom, Items = change.ItemsJson });
            // The companies were saved before this, so every line is done.
            db.BatchLines.AddRange(change.BatchCompanies.Select(t => new ChangeBatchLine { BatchId = batch, TenantId = t, State = BatchLineState.Done }));
        }

        db.Changes.Add(new PlatformSettingChange
        {
            Id = change.Id, BatchId = change.BatchId, ActorId = change.ActorId, ActorKind = change.ActorKind, Reason = change.Reason, EffectiveFrom = change.EffectiveFrom,
            State = change.State, Items = change.ItemsJson, Effect = change.Effect,
        });
        foreach (var planned in change.Items)
        {
            var (item, _, value, state) = planned;
            if (planned.Policy is { } policy)
            {
                db.Policies.Add(new SettingPolicy
                {
                    Id = policy.Id, Key = item.Key, Level = item.Level, ScopeId = item.ScopeId, Range = policy.Range is null ? null : SettingJson.Write(policy.Range).GetRawText(),
                    EffectiveFrom = policy.From, ChangeId = change.Id,
                });
            }

            if (value is not null)
            {
                db.Values.Add(new PlatformSettingValue
                {
                    Id = value.Id, Key = item.Key, Level = item.Level, ScopeId = item.ScopeId, Value = Raw(value.Value), IsInherit = value.Value is null,
                    IsLocked = value.IsLocked, IsRangeException = value.IsRangeException, EffectiveFrom = value.From, ChangeId = change.Id,
                });
            }

            if (state is not null)
            {
                db.ItemStates.Add(new PlatformOptionState
                {
                    Id = state.Id, ItemId = item.OptionId!.Value, Level = item.Level, ScopeId = item.ScopeId, State = state.Status, SortOrder = state.SortOrder,
                    NameAr = state.NameAr, NameEn = state.NameEn, IsLocked = state.IsLocked, EffectiveFrom = state.From, ChangeId = change.Id,
                });
            }
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<ISettingChange?> FindAsync(RecordId id, CancellationToken ct) => await db.Changes.SingleOrDefaultAsync(c => c.Id == id, ct);

    public async Task CancelAsync(ISettingChange change, DateTime now, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(change);
        ChangeRows.Cancel(change, now,
        [
            .. await db.Values.Where(v => v.ChangeId == change.Id).ToListAsync(ct), .. await db.ItemStates.Where(s => s.ChangeId == change.Id).ToListAsync(ct),
            .. await db.Policies.Where(p => p.ChangeId == change.Id).ToListAsync(ct),
        ]);
        await db.SaveChangesAsync(ct);
    }

    /// <summary>The companies that a range changed.</summary>
    public async Task<IReadOnlyList<int>> CompaniesOfAsync(RecordId batch, CancellationToken ct) =>
        await db.BatchLines.Where(l => l.BatchId == batch).Select(l => l.TenantId).ToListAsync(ct);

    public async Task<LastEdit?> LastEditAsync(
        IReadOnlyCollection<string> keys, IReadOnlyCollection<RecordId> options, IReadOnlyCollection<string>? markets, CancellationToken ct) => ChangeRows.Last(
        await db.Values.Where(v => keys.Contains(v.Key) && (markets == null || v.Level != SettingLevel.Market || markets.Contains(v.ScopeId))).OrderByDescending(v => v.ChangedAt).Select(v => new LastEdit(v.ChangedBy, v.ChangedAt)).FirstOrDefaultAsync(ct),
        await db.Policies.Where(p => keys.Contains(p.Key) && (markets == null || p.Level != SettingLevel.Market || markets.Contains(p.ScopeId))).OrderByDescending(p => p.ChangedAt).Select(p => new LastEdit(p.ChangedBy, p.ChangedAt)).FirstOrDefaultAsync(ct),
        await db.ItemStates.Where(s => options.Contains(s.ItemId) && (markets == null || s.Level != SettingLevel.Market || markets.Contains(s.ScopeId))).OrderByDescending(s => s.ChangedAt).Select(s => new LastEdit(s.ChangedBy, s.ChangedAt)).FirstOrDefaultAsync(ct));

    private static string? Raw(JsonElement? value) => value?.GetRawText();
}

public sealed class CompanyChangeStore(CompanySettingsContext db) : IChangeStore
{
    public Task InTransactionAsync(Func<CancellationToken, Task> work, CancellationToken ct) => db.Session.InTransactionAsync(work, ct);

    public async Task RaiseVersionAsync(CancellationToken ct)
    {
        (await VersionRows.LockAsync(db.Versions, ct)).Version++;
        await db.SaveChangesAsync(ct);
    }

    public async Task AddAsync(NewChange change, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(change);
        db.Changes.Add(new SettingChange
        {
            Id = change.Id, BatchId = change.BatchId, ActorId = change.ActorId, ActorKind = change.ActorKind, Reason = change.Reason, EffectiveFrom = change.EffectiveFrom,
            State = change.State, Items = change.ItemsJson, Effect = change.Effect,
        });
        foreach (var (item, record, value, state) in change.Items)
        {
            if (value is not null && record is not null)
            {
                db.RecordValues.Add(new RecordSettingValue
                {
                    Id = value.Id, Key = item.Key, RecordType = record.Kind, RecordId = record.Id, Value = Raw(value.Value), IsInherit = value.Value is null,
                    EffectiveFrom = value.From, ChangeId = change.Id,
                });
            }
            else if (value is not null)
            {
                db.Values.Add(new SettingValue
                {
                    Id = value.Id, Key = item.Key, Level = item.Level, ScopeId = item.ScopeId, Value = Raw(value.Value), IsInherit = value.Value is null,
                    IsLocked = value.IsLocked, IsRangeException = value.IsRangeException, EffectiveFrom = value.From, ChangeId = change.Id,
                });
            }

            if (state is not null)
            {
                db.ItemStates.Add(new OptionState
                {
                    Id = state.Id, ItemId = item.OptionId!.Value, Level = item.Level, ScopeId = item.ScopeId, State = state.Status, SortOrder = state.SortOrder,
                    NameAr = state.NameAr, NameEn = state.NameEn, IsLocked = state.IsLocked, EffectiveFrom = state.From, ChangeId = change.Id,
                });
            }
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<ISettingChange?> FindAsync(RecordId id, CancellationToken ct) => await db.Changes.SingleOrDefaultAsync(c => c.Id == id, ct);

    /// <summary>What a range planned here, while nobody has cancelled it.</summary>
    public async Task<RecordId?> FindInBatchAsync(RecordId batch, CancellationToken ct) =>
        (await db.Changes.SingleOrDefaultAsync(c => c.BatchId == batch && c.State == ChangeState.Scheduled, ct))?.Id;

    public async Task CancelAsync(ISettingChange change, DateTime now, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(change);
        ChangeRows.Cancel(change, now,
        [
            .. await db.Values.Where(v => v.ChangeId == change.Id).ToListAsync(ct), .. await db.ItemStates.Where(s => s.ChangeId == change.Id).ToListAsync(ct),
            .. await db.RecordValues.Where(v => v.ChangeId == change.Id).ToListAsync(ct),
        ]);
        await db.SaveChangesAsync(ct);
    }

    public async Task<LastEdit?> LastEditAsync(
        IReadOnlyCollection<string> keys, IReadOnlyCollection<RecordId> options, IReadOnlyCollection<string>? markets, CancellationToken ct) => ChangeRows.Last(
        await db.Values.Where(v => keys.Contains(v.Key)).OrderByDescending(v => v.ChangedAt).Select(v => new LastEdit(v.ChangedBy, v.ChangedAt)).FirstOrDefaultAsync(ct),
        await db.RecordValues.Where(v => keys.Contains(v.Key)).OrderByDescending(v => v.ChangedAt).Select(v => new LastEdit(v.ChangedBy, v.ChangedAt)).FirstOrDefaultAsync(ct),
        await db.ItemStates.Where(s => options.Contains(s.ItemId)).OrderByDescending(s => s.ChangedAt).Select(s => new LastEdit(s.ChangedBy, s.ChangedAt)).FirstOrDefaultAsync(ct));

    private static string? Raw(JsonElement? value) => value?.GetRawText();
}

internal static class ChangeRows
{
    public static void Cancel(ISettingChange change, DateTime now, IEnumerable<IStartsOn> rows)
    {
        change.State = ChangeState.Cancelled;
        foreach (var row in rows)
        {
            row.CancelledAt = now;
        }
    }

    public static LastEdit? Last(params LastEdit?[] edits) => edits.OfType<LastEdit>().MaxBy(e => e.At);
}
