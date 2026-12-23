using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Erp.Audit.Data;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Erp.Audit.Jobs;

public sealed class SealSettings
{
    public const string Section = "AuditSeal";

    /// <summary>A folder that is copied off this server (deploy/backup). A person who can change the database must not be able to change it.</summary>
    public string CopyFolder { get; set; } = "";
}

/// <summary>Keeps the seal in another place.</summary>
public interface ISealCopy
{
    Task CopyAsync(string owner, DateOnly day, int lines, string hash, CancellationToken ct);
}

public sealed class FolderSealCopy(IOptions<SealSettings> settings) : ISealCopy
{
    public async Task CopyAsync(string owner, DateOnly day, int lines, string hash, CancellationToken ct)
    {
        var folder = settings.Value.CopyFolder;
        if (string.IsNullOrWhiteSpace(folder))
        {
            throw new InvalidOperationException("Set AuditSeal:CopyFolder. A seal that stays only beside the log proves nothing.");
        }

        Directory.CreateDirectory(folder);
        var line = string.Create(CultureInfo.InvariantCulture, $"{owner}\t{day:yyyy-MM-dd}\t{lines}\t{hash}\n");
        await File.AppendAllTextAsync(Path.Combine(folder, string.Create(CultureInfo.InvariantCulture, $"seals-{day:yyyy-MM}.tsv")), line, ct);
    }
}

/// <summary>
/// Each night: a hash of the lines of every finished day that has no seal yet, copied off the server (T-13).
/// Each hash covers the one before it, so removing a whole day also shows. Days are in UTC, like the lines.
/// </summary>
public sealed class SealDayJob(AuditContext log, PlatformAuditContext platform, ISealCopy copy, IClock clock) : IDailyCompanyJob
{
    public static string Name => "seal_audit";

    public static TimeOnly At => new(3, 0);

    /// <summary>The run of the platform's own company also seals the log that belongs to no company.</summary>
    public async Task RunAsync(CompanyRecord company, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(company);
        await SealCompanyAsync(ct);
        if (company.Place.IsPlatform)
        {
            await SealPlatformAsync(ct);
        }
    }

    public async Task SealCompanyAsync(CancellationToken ct = default)
    {
        var last = await log.Seals.AsNoTracking().OrderByDescending(s => s.Day).FirstOrDefaultAsync(ct);
        var first = last?.Day.AddDays(1) ?? await FirstDayAsync(log.Entries, ct);
        var hash = last?.Hash ?? "";
        for (var day = first; day < DateOnly.FromDateTime(clock.UtcNow); day = day.Value.AddDays(1))
        {
            (hash, var lines) = await HashAsync(log.Entries, day.Value, hash, ct);
            var owner = log.TenantId.ToString(CultureInfo.InvariantCulture);
            await copy.CopyAsync(owner, day.Value, lines, hash, ct);
            log.Seals.Add(new AuditSeal { Day = day.Value, Lines = lines, Hash = hash, CopiedAt = clock.UtcNow });
            await log.SaveChangesAsync(ct);
        }
    }

    public async Task SealPlatformAsync(CancellationToken ct = default)
    {
        var last = await platform.Seals.AsNoTracking().OrderByDescending(s => s.Day).FirstOrDefaultAsync(ct);
        var first = last?.Day.AddDays(1) ?? await FirstDayAsync(platform.Entries, ct);
        var hash = last?.Hash ?? "";
        for (var day = first; day < DateOnly.FromDateTime(clock.UtcNow); day = day.Value.AddDays(1))
        {
            (hash, var lines) = await HashAsync(platform.Entries, day.Value, hash, ct);
            await copy.CopyAsync("platform", day.Value, lines, hash, ct);
            platform.Seals.Add(new PlatformAuditSeal { Day = day.Value, Lines = lines, Hash = hash, CopiedAt = clock.UtcNow });
            await platform.SaveChangesAsync(ct);
        }
    }

    /// <summary>The same calculation again, to check a day against its seal.</summary>
    public async Task<bool> IsUntouchedAsync(DateOnly day, CancellationToken ct = default)
    {
        var seal = await log.Seals.AsNoTracking().SingleAsync(s => s.Day == day, ct);
        var before = await log.Seals.AsNoTracking().Where(s => s.Day == day.AddDays(-1)).Select(s => s.Hash).SingleOrDefaultAsync(ct);
        var (hash, lines) = await HashAsync(log.Entries, day, before ?? "", ct);
        return hash == seal.Hash && lines == seal.Lines;
    }

    private static async Task<DateOnly?> FirstDayAsync<T>(IQueryable<T> entries, CancellationToken ct) where T : class, IAuditLine =>
        await entries.OrderBy(e => e.At).Select(e => (DateTime?)e.At).FirstOrDefaultAsync(ct) is { } at ? DateOnly.FromDateTime(at) : null;

    private static async Task<(string Hash, int Lines)> HashAsync<T>(IQueryable<T> entries, DateOnly day, string before, CancellationToken ct) where T : class, IAuditLine
    {
        var from = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var to = from.AddDays(1);
        using var sha = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        sha.AppendData(Encoding.UTF8.GetBytes(before));
        var lines = 0;
        await foreach (var e in entries.AsNoTracking().Where(e => e.At >= from && e.At < to).OrderBy(e => e.Id).AsAsyncEnumerable().WithCancellation(ct))
        {
            // \u001f separates the parts, so moving text from one column to the next changes the hash.
            sha.AppendData(Encoding.UTF8.GetBytes(string.Join('\u001f', e.Id, e.At.Ticks, e.ActorId, e.ActorKind, e.OnBehalfOf, e.AccessGrantId, e.Action, e.RecordKind, e.RecordId, e.RecordLabel, e.Changes, e.Reason, e.Ip, e.RequestId) + "\u001e"));
            lines++;
        }

        return (Convert.ToHexStringLower(sha.GetHashAndReset()), lines);
    }
}
