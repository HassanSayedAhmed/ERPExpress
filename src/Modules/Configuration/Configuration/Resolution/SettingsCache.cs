using System.Collections.Concurrent;
using System.Data.Common;
using Erp.Configuration.Contracts;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Erp.Configuration.Resolution;

/// <summary>
/// The settings in the memory of this process (C-08). <see cref="CheckAsync"/> reads the version numbers and then only what
/// changed. The process that saved a change reads it at once. When a store is slow or stopped, the answers come from memory.
/// </summary>
public sealed partial class SettingsCache(IServiceScopeFactory scopes, EveryCompanyReader every, IClock clock, ILogger<SettingsCache> log) : IDisposable
{
    private readonly SemaphoreSlim _platformTurn = new(1, 1);
    private readonly ConcurrentDictionary<int, Entry> _companies = new();
    private Checked<PlatformSettings>? _platform;
    private SettingsSnapshot? _forPlatform;

    /// <summary>After each round, and at once after a change of this process. What moved shows in <see cref="SettingsSnapshot.Version"/>.</summary>
    public event EventHandler? Refreshed;

    /// <summary>The settings of a company now, or of the platform itself without a number.</summary>
    public async ValueTask<SettingsSnapshot> GetAsync(int? tenantId, CancellationToken ct = default)
    {
        var platform = Volatile.Read(ref _platform) ?? await ReadPlatformAsync(ct);
        var now = clock.UtcNow;
        if (tenantId is not { } tenant)
        {
            var kept = Volatile.Read(ref _forPlatform);
            if (kept is null || kept.Platform != platform.Value || !kept.IsRightAt(now))
            {
                Volatile.Write(ref _forPlatform, kept = new SettingsSnapshot(platform.Value, CompanySettings.Empty, CompanyFacts.Platform, now));
            }

            return kept;
        }

        var entry = _companies.TryGetValue(tenant, out var found) ? found : await ReadCompanyAsync(tenant, ct);
        return entry.Now(platform.Value, now);
    }

    /// <summary>
    /// The time that the values of this process are right for (C-09). It is the last time that both stores were asked, because
    /// something that another server saved after it is not here yet.
    /// </summary>
    public DateTime AsOf(SettingsSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var asked = Volatile.Read(ref _platform)?.AskedAt ?? DateTime.UnixEpoch;
        if (snapshot.Facts.TenantId is { } tenant && _companies.TryGetValue(tenant, out var entry) && entry.Own.AskedAt < asked)
        {
            asked = entry.Own.AskedAt;
        }

        return asked > snapshot.StartedAt ? asked : snapshot.StartedAt;
    }

    /// <summary>The companies that this process keeps in memory.</summary>
    public IReadOnlyCollection<int> Known => [.. _companies.Keys];

    /// <summary>
    /// Reads again what this process changed itself. Without a number, it is the platform. The change is saved already, so a
    /// fault here is not a fault of the change: the next round reads it.
    /// </summary>
    public async Task ReadAgainAsync(int? tenantId, CancellationToken ct = default)
    {
        await TryAsync("own change", async () =>
        {
            if (tenantId is { } tenant)
            {
                await ReadCompanyAsync(tenant, ct);
            }
            else
            {
                await ReadPlatformAsync(ct);
            }
        });
        Refreshed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// One round: asks each store for its numbers and reads what moved. A store that does not answer is skipped until the
    /// next round. Gives false if one was skipped.
    /// </summary>
    public async Task<bool> CheckAsync(CancellationToken ct = default)
    {
        var all = await TryAsync("platform", () => CheckPlatformAsync(ct));
        var facts = new List<CompanyRecord>();
        all &= await TryAsync("companies", async () => facts.AddRange(await FindAsync([.. _companies.Keys], ct)));
        foreach (var store in facts.GroupBy(f => f.Place.StoreName))
        {
            all &= await TryAsync(store.Key, () => CheckStoreAsync(store.Key, [.. store], ct));
        }

        Refreshed?.Invoke(this, EventArgs.Empty);
        return all;
    }

    public void Dispose() => _platformTurn.Dispose();

    private async Task CheckPlatformAsync(CancellationToken ct)
    {
        if (Volatile.Read(ref _platform) is not { } kept)
        {
            await ReadPlatformAsync(ct);
            return;
        }

        var askedAt = clock.UtcNow;
        await using var scope = scopes.CreateAsyncScope();
        if (await scope.ServiceProvider.GetRequiredService<PlatformSettingsReader>().VersionAsync(ct) != kept.Value.Version)
        {
            await ReadPlatformAsync(ct);
        }
        else
        {
            // If another call read a newer one in between, that one stays.
            Interlocked.CompareExchange(ref _platform, kept with { AskedAt = askedAt }, kept);
        }
    }

    private async Task CheckStoreAsync(string store, IReadOnlyList<CompanyRecord> companies, CancellationToken ct)
    {
        var askedAt = clock.UtcNow;
        var versions = await every.VersionsAsync(store, ct);
        foreach (var company in companies)
        {
            var tenant = company.Place.TenantId;
            if (!_companies.TryGetValue(tenant, out var entry))
            {
                continue;
            }

            if (versions.GetValueOrDefault(tenant) != entry.Own.Value.Version || entry.Facts.MarketCode != company.MarketCode)
            {
                await ReadCompanyAsync(company, ct);
            }
            else
            {
                entry.Own = entry.Own with { AskedAt = askedAt };
            }
        }
    }

    private async Task<Checked<PlatformSettings>> ReadPlatformAsync(CancellationToken ct)
    {
        await _platformTurn.WaitAsync(ct);
        try
        {
            var askedAt = clock.UtcNow;
            await using var scope = scopes.CreateAsyncScope();
            var read = new Checked<PlatformSettings>(await scope.ServiceProvider.GetRequiredService<PlatformSettingsReader>().ReadAsync(ct), askedAt);
            Volatile.Write(ref _platform, read);
            return read;
        }
        finally
        {
            _platformTurn.Release();
        }
    }

    private async Task<Entry> ReadCompanyAsync(int tenantId, CancellationToken ct) =>
        await ReadCompanyAsync((await FindAsync([tenantId], ct)).SingleOrDefault() ?? throw new InvalidOperationException($"There is no company {tenantId}."), ct);

    private async Task<Entry> ReadCompanyAsync(CompanyRecord company, CancellationToken ct)
    {
        var askedAt = clock.UtcNow;
        await using var scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CallContext>().Enter(company.Place);
        var read = new Checked<CompanySettings>(await scope.ServiceProvider.GetRequiredService<CompanySettingsReader>().ReadAsync(ct), askedAt);
        var entry = new Entry(new CompanyFacts(company.Place.TenantId, company.MarketCode), read);
        // Two reads can end in the other order. The newer version stays.
        return _companies.AddOrUpdate(
            company.Place.TenantId, entry,
            (_, kept) => kept.Own.Value.Version > read.Value.Version ? kept : entry);
    }

    private async Task<IReadOnlyList<CompanyRecord>> FindAsync(IReadOnlyCollection<int> tenantIds, CancellationToken ct)
    {
        if (tenantIds.Count == 0)
        {
            return [];
        }

        await using var scope = scopes.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindManyAsync(tenantIds, ct);
    }

    private async Task<bool> TryAsync(string store, Func<Task> work)
    {
        try
        {
            await work();
            return true;
        }
        catch (Exception e) when (e is DbException or InvalidOperationException or TimeoutException)
        {
            LogSkipped(log, e, store);
            return false;
        }
    }

    [LoggerMessage(LogLevel.Warning, "The settings of {Store} could not be checked. The answers come from memory until the next round")]
    private static partial void LogSkipped(ILogger log, Exception e, string store);

    private sealed record Checked<T>(T Value, DateTime AskedAt);

    private sealed class Entry(CompanyFacts facts, Checked<CompanySettings> own)
    {
        private SettingsSnapshot? _snapshot;

        public CompanyFacts Facts => facts;

        public Checked<CompanySettings> Own { get; set; } = own;

        public SettingsSnapshot Now(PlatformSettings platform, DateTime now)
        {
            var kept = Volatile.Read(ref _snapshot);
            if (kept is null || kept.Platform != platform || !kept.IsRightAt(now))
            {
                kept = new SettingsSnapshot(platform, Own.Value, facts, now);
                Volatile.Write(ref _snapshot, kept);
            }

            return kept;
        }
    }
}
