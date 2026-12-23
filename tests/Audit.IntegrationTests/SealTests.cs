using Erp.Audit.Data;
using Erp.Audit.Jobs;
using Erp.Customization.Contracts;
using Erp.TestKits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Audit.IntegrationTests;

/// <summary>T033: a later change of a finished day can be proven.</summary>
public sealed class SealTests(TestDatabase database)
{
    [Fact]
    public async Task Each_finished_day_gets_one_seal_and_a_copy_and_a_change_shows()
    {
        await AddLineAsync();
        database.Clock.Add(TimeSpan.FromDays(1));
        await AddLineAsync();
        database.Clock.Add(TimeSpan.FromDays(2));

        await using (var scope = await database.InAsync(TestDatabase.StyleCorner))
        {
            var job = scope.ServiceProvider.GetRequiredService<SealDayJob>();
            await job.SealCompanyAsync();
            await job.SealCompanyAsync(); // A repeat adds nothing.
        }

        await using var after = await database.InAsync(TestDatabase.StyleCorner);
        var check = after.ServiceProvider.GetRequiredService<SealDayJob>();
        var seals = await after.ServiceProvider.GetRequiredService<AuditContext>().Seals.OrderBy(s => s.Day).ToListAsync();
        Assert.Equal(3, seals.Count);
        Assert.True(seals[0].Lines > 0 && seals[1].Lines > 0);
        Assert.Equal(0, seals[2].Lines); // A day without lines has a seal too, so a removed day shows.
        Assert.Equal(DateOnly.FromDateTime(database.Clock.UtcNow).AddDays(-1), seals[^1].Day);
        Assert.All(seals, s => Assert.True(check.IsUntouchedAsync(s.Day).Result));

        var copies = Directory.GetFiles(database.SealFolder).SelectMany(File.ReadAllLines).ToList();
        Assert.All(seals, s => Assert.Contains(copies, line => line.EndsWith(s.Hash, StringComparison.Ordinal)));

        await using var admin = await database.AsAdminAsync("stylecorner");
        var tenant = await database.TenantIdAsync(TestDatabase.StyleCorner);
        await admin.EnterAsync(tenant);
        await admin.AskAsync("update top (1) aud.AuditEntry set Reason = N'اتغيّر'");
        Assert.False(await check.IsUntouchedAsync(seals[0].Day) && await check.IsUntouchedAsync(seals[1].Day));
    }

    private async Task AddLineAsync()
    {
        await using var scope = await database.InAsync(TestDatabase.StyleCorner);
        await scope.ServiceProvider.GetRequiredService<IConfigItems>().ApplyAsync(NoteType.Kind, $"seal-{Guid.NewGuid():N}", NoteType.Body("x"), "تجربة");
    }
}
