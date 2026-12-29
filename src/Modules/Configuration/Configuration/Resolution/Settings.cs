using System.Data.Common;
using Erp.Configuration.Contracts;
using Erp.Configuration.Data;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Http;
using Microsoft.EntityFrameworkCore;

namespace Erp.Configuration.Resolution;

public sealed class Settings(SettingsCache cache, CallContext call, IClock clock, Func<CompanySettingsContext> openCompany) : ISettings
{
    public async ValueTask<T> GetAsync<T>(SettingKey<T> key, SettingPlace? place = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        var (snapshot, here) = await OpenAsync(place, ct);
        var found = here.Record is null
            ? snapshot.Find(key.Key, here)
            : snapshot.FindAt(key.Key, here, clock.UtcNow, await OfRecordAsync(key.Key, here.Record, ct));
        return SettingJson.Read<T>(found.Value);
    }

    public async ValueTask<IReadOnlyDictionary<RecordId, T>> GetForRecordsAsync<T>(
        SettingKey<T> key, string recordKind, IReadOnlyCollection<RecordId> ids, SettingPlace? place = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(ids);
        var (snapshot, here) = await OpenAsync(place, ct);
        // Above the records the answer is the same for all of them. If it is locked, or no record has its own value, that is the answer.
        var above = snapshot.Find(key.Key, here with { Record = null });
        var shared = SettingJson.Read<T>(above.Value);
        var isOpen = above.LockedBy is null && snapshot.Platform.Define(key.Key).RecordTypes.Contains(recordKind);
        var own = isOpen ? await OfRecordsAsync(key.Key, recordKind, ids, ct) : [];
        var now = clock.UtcNow;
        return ids.Distinct().ToDictionary(id => id, id => own.TryGetValue(id, out var rows) && rows.InForce(now) is { Value: { } value }
            ? SettingJson.Read<T>(value)
            : shared);
    }

    public async ValueTask<SettingExplained> ExplainAsync(string key, SettingPlace? place = null, CancellationToken ct = default)
    {
        var (snapshot, here) = await OpenAsync(place, ct);
        return snapshot.Explain(key, here, clock.UtcNow, here.Record is null ? null : await OfRecordAsync(key, here.Record, ct));
    }

    public async ValueTask<T> GetAtAsync<T>(SettingKey<T> key, DateTime time, SettingPlace? place = null, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        var (snapshot, here) = await OpenAsync(place, ct);
        return SettingJson.Read<T>(snapshot.FindAt(key.Key, here, time, here.Record is null ? null : await OfRecordAsync(key.Key, here.Record, ct)).Value);
    }

    public async ValueTask<IReadOnlyList<Option>> GetOptionsAsync(string listKey, SettingPlace? place = null, CancellationToken ct = default)
    {
        var (snapshot, here) = await OpenAsync(place, ct);
        return [.. snapshot.Options(listKey, here).Where(o => o.Status == OptionStatus.On)];
    }

    public async ValueTask<Option?> FindOptionAsync(string listKey, RecordId id, SettingPlace? place = null, CancellationToken ct = default)
    {
        var (snapshot, here) = await OpenAsync(place, ct);
        return snapshot.Options(listKey, here).SingleOrDefault(o => o.Id == id);
    }

    public async ValueTask<CurrentSettings> CurrentAsync(SettingPlace? place = null, CancellationToken ct = default)
    {
        var (snapshot, here) = await OpenAsync(place, ct);
        var asOf = cache.AsOf(snapshot);
        return new CurrentSettings(asOf, snapshot.Version, new SettingsView(snapshot.Platform, snapshot.Company, snapshot.Facts, here, asOf));
    }

    private async ValueTask<(SettingsSnapshot Snapshot, SettingPlace Place)> OpenAsync(SettingPlace? place, CancellationToken ct)
    {
        var here = place ?? (call.CompanyOrNull is { } company ? SettingPlace.Of(company.TenantId) : SettingPlace.Platform);
        // The settings of a company say what it pays and what it hides, so another company may not ask for them.
        if (here.TenantId is { } asked && call.CompanyOrNull is { IsPlatform: false } own && own.TenantId != asked)
        {
            throw new InvalidOperationException("The call of one company asked for the settings of another.");
        }

        return (await cache.GetAsync(here.TenantId, ct), here);
    }

    private async Task<IReadOnlyList<TimedValue>> OfRecordAsync(string key, SettingRecord record, CancellationToken ct) =>
        (await OfRecordsAsync(key, record.Kind, [record.Id], ct)).GetValueOrDefault(record.Id) ?? [];

    private async Task<Dictionary<RecordId, TimedValue[]>> OfRecordsAsync(string key, string kind, IReadOnlyCollection<RecordId> ids, CancellationToken ct)
    {
        var rows = await openCompany().RecordValues.AsNoTracking()
            .Where(v => v.Key == key && v.RecordType == kind && ids.Contains(v.RecordId) && v.CancelledAt == null)
            .OrderBy(v => v.EffectiveFrom).ThenBy(v => v.Id).ToListAsync(ct);
        return rows.GroupBy(r => r.RecordId).ToDictionary(
            g => g.Key, g => g.Select(r => new TimedValue(r.Id, RowReader.Json(r.Value), false, r.EffectiveFrom, r.ChangeId)).ToArray());
    }
}

/// <summary>The version on every answer (C-08): of the company of the call, or of the platform when there is none.</summary>
public sealed class CallConfigVersion(SettingsCache cache, CallContext call) : IConfigVersion
{
    public async ValueTask<string?> FindAsync(CancellationToken ct = default)
    {
        try
        {
            return (await cache.GetAsync(call.CompanyOrNull?.TenantId, ct)).Version;
        }
        catch (Exception e) when (e is DbException or InvalidOperationException or OperationCanceledException)
        {
            // This runs while an answer is written, also the answer "the database is down".
            return null;
        }
    }
}
