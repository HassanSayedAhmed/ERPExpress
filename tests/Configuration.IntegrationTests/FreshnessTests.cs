using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T215: answers from memory while a store is slow or stopped, and a planned change that still starts on time (C-04, C-08).</summary>
public sealed class FreshnessTests(TestDatabase db)
{
    [Fact]
    public async Task The_answers_go_on_from_memory_when_no_store_answers_and_a_planned_change_still_starts()
    {
        var company = await db.AddCompanyAsync("no-store");
        await using var other = db.NewServices().BuildServiceProvider();
        await new Person(db).SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(7), company, from: db.Clock.UtcNow.AddHours(1));
        Assert.Equal(new Limit(3), await ValueAsync(other, company));
        var before = (await other.GetRequiredService<SettingsCache>().GetAsync(company)).Version;

        // Every version row is locked, so each check waits until it gives up.
        await using (var platform = await db.AsAdminAsync("platform"))
        await using (var hold = (SqlTransaction)await platform.BeginTransactionAsync())
        {
            await using var command = platform.CreateCommand();
            command.Transaction = hold;
            command.CommandText = "update plat.ConfigVersion set Version = Version";
            await command.ExecuteNonQueryAsync();
            using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var check = other.GetRequiredService<SettingsCache>().CheckAsync(limit.Token);
            Assert.Equal(new Limit(3), await ValueAsync(other, company));
            db.Clock.Add(TimeSpan.FromHours(2));
            Assert.Equal(new Limit(7), await ValueAsync(other, company));
            Assert.NotEqual(before, (await other.GetRequiredService<SettingsCache>().GetAsync(company)).Version);
            await Record.ExceptionAsync(() => check);
        }

        Assert.True(await other.GetRequiredService<SettingsCache>().CheckAsync());
        Assert.Equal(new Limit(7), await ValueAsync(other, company));
    }

    [Fact]
    public async Task A_store_that_is_down_is_skipped_and_the_others_are_read()
    {
        var company = await db.AddCompanyAsync("store-down");
        await using var other = db.NewServices().BuildServiceProvider();
        var cache = other.GetRequiredService<SettingsCache>();
        var style = await db.TenantIdAsync(TestDatabase.StyleCorner);
        await cache.GetAsync(company);
        await cache.GetAsync(style);
        await new Person(db).SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(6), company);
        // The server cannot read the numbers of the other store for a moment.
        await using var admin = await db.AsAdminAsync(TestDatabase.StyleCorner);
        await admin.AskAsync("deny select on cfg.ConfigVersion to erp_reader");
        try
        {
            Assert.False(await cache.CheckAsync());
            Assert.Equal(new Limit(6), await ValueAsync(other, company));
            Assert.Equal(new Limit(3), await ValueAsync(other, style));
        }
        finally
        {
            await admin.AskAsync("grant select on cfg.ConfigVersion to erp_reader");
        }

        Assert.True(await cache.CheckAsync());
    }

    private static async Task<Limit> ValueAsync(IServiceProvider services, int company) =>
        SettingJson.Read<Limit>((await services.GetRequiredService<SettingsCache>().GetAsync(company)).Find(SampleSettings.MaxAttempts.Key, SettingPlace.Platform).Value);
}
