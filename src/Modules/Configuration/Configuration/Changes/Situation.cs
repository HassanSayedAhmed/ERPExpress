using Erp.Configuration.Contracts;
using Erp.Configuration.Data;
using Erp.Configuration.Resolution;
using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.Changes;

/// <summary>The settings that a change can reach, before it or with it.</summary>
/// <param name="Platform">The platform store.</param>
/// <param name="Companies">One company, or every one under the platform or the market. A place without a number is a market with nobody in it yet.</param>
public sealed record Situation(PlatformSettings Platform, IReadOnlyList<CompanyNow> Companies);

public sealed record LastEdit(RecordId? By, DateTime At);

/// <summary>Reads the stores as they are now, never from memory: a change must not be checked against old values.</summary>
public sealed class SituationReader(IServiceScopeFactory scopes, EveryCompany every)
{
    public async Task<Situation> ReadAsync(int? tenantId, CancellationToken ct)
    {
        PlatformSettings platform;
        await using (var scope = scopes.CreateAsyncScope())
        {
            platform = await scope.ServiceProvider.GetRequiredService<PlatformSettingsReader>().ReadAsync(ct, withVersion: false);
        }

        if (tenantId is not { } tenant)
        {
            return new Situation(platform, await every.ReadAsync(ct));
        }

        await using var inside = scopes.CreateAsyncScope();
        var company = await EnterAsync(inside.ServiceProvider, tenant, ct);
        var own = await inside.ServiceProvider.GetRequiredService<CompanySettingsReader>().ReadAsync(ct, withVersion: false);
        return new Situation(platform, [new CompanyNow(new CompanyFacts(tenant, company.MarketCode), own)]);
    }

    /// <summary>The rows of one record, in the order of their start.</summary>
    public async Task<IReadOnlyList<TimedValue>> OfRecordAsync(int tenantId, string key, SettingRecord record, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(record);
        await using var scope = scopes.CreateAsyncScope();
        await EnterAsync(scope.ServiceProvider, tenantId, ct);
        var rows = await scope.ServiceProvider.GetRequiredService<CompanySettingsContext>().RecordValues.AsNoTracking()
            .Where(v => v.Key == key && v.RecordType == record.Kind && v.RecordId == record.Id && v.CancelledAt == null)
            .OrderBy(v => v.EffectiveFrom).ThenBy(v => v.Id).ToListAsync(ct);
        return [.. rows.Select(r => new TimedValue(r.Id, RowReader.Json(r.Value), false, r.EffectiveFrom, r.ChangeId))];
    }

    /// <summary>Who changed one of these last, and when, for «حد تاني غيّر الإعداد ده».</summary>
    public async Task<LastEdit?> LastEditAsync(int? tenantId, IReadOnlyCollection<string> keys, IReadOnlyCollection<RecordId> options, IReadOnlyCollection<string>? markets, CancellationToken ct)
    {
        var edits = new List<LastEdit?>();
        await using (var scope = scopes.CreateAsyncScope())
        {
            edits.Add(await scope.ServiceProvider.GetRequiredService<PlatformChangeStore>().LastEditAsync(keys, options, markets, ct));
        }

        if (tenantId is { } tenant)
        {
            await using var inside = scopes.CreateAsyncScope();
            await EnterAsync(inside.ServiceProvider, tenant, ct);
            edits.Add(await inside.ServiceProvider.GetRequiredService<CompanyChangeStore>().LastEditAsync(keys, options, markets, ct));
        }

        return edits.OfType<LastEdit>().MaxBy(e => e.At);
    }

    private static async Task<CompanyRecord> EnterAsync(IServiceProvider scope, int tenantId, CancellationToken ct)
    {
        var company = (await scope.GetRequiredService<ICompanyDirectory>().FindManyAsync([tenantId], ct)).Single();
        scope.GetRequiredService<CallContext>().Enter(company.Place);
        return company;
    }
}
