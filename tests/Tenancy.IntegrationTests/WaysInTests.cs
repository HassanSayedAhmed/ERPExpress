using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Erp.Tenancy.Contracts;
using Erp.Tenancy.Data;
using Erp.Tenancy.Data.Access;
using Erp.TestKits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Tenancy.IntegrationTests;

/// <summary>What the module answers to the others: which companies there are, and which grants are valid now.</summary>
public sealed class WaysInTests(TestDatabase database)
{
    [Fact]
    public async Task The_directory_gives_each_company_with_its_database_and_state()
    {
        await using var scope = database.Services.CreateAsyncScope();
        var companies = scope.ServiceProvider.GetRequiredService<ICompanyDirectory>();
        var volt = await companies.FindAsync(TestDatabase.Volt);
        var own = await companies.FindAsync(TestDatabase.StyleCorner);
        Assert.Equal(("shared", TenantStatus.Active, false), (volt!.Place.StoreName, volt.Status, volt.IsClosed));
        Assert.NotEqual(volt.Place.StoreName, own!.Place.StoreName);
        Assert.Null(await companies.FindAsync("nobody"));
        Assert.True((await companies.FindPlatformAsync())!.Place.IsPlatform);
        Assert.Equal([volt, own], await companies.FindManyAsync([own.Place.TenantId, volt.Place.TenantId, 9999]));
        Assert.Equal(4, (await companies.ListAsync()).Count);
    }

    [Fact]
    public async Task A_grant_is_valid_only_between_its_start_and_its_end()
    {
        var user = NewId();
        var now = database.Clock.UtcNow;
        await GrantAsync(user, TestDatabase.Volt, now.AddHours(1), now.AddHours(2));
        Assert.Empty(await ValidAsync(user));
        database.Clock.Add(TimeSpan.FromMinutes(90));
        Assert.Single(await ValidAsync(user));
        database.Clock.Add(TimeSpan.FromMinutes(31));
        Assert.Empty(await ValidAsync(user));
    }

    [Fact]
    public async Task The_grant_that_allows_more_comes_first()
    {
        var user = NewId();
        var now = database.Clock.UtcNow;
        await GrantAsync(user, TestDatabase.Volt, now, now.AddHours(9), readOnly: true);
        await GrantAsync(user, TestDatabase.Volt, now, now.AddHours(1));
        await GrantAsync(user, TestDatabase.Volt, now, now.AddHours(3));
        Assert.Equal([(false, 3), (false, 1), (true, 9)], (await ValidAsync(user)).Select(g => (g.ReadOnly, (int)Math.Round((g.EndsAt - now).TotalHours))));
    }

    [Fact]
    public async Task Only_an_active_implementer_has_the_grants_of_one()
    {
        var user = NewId();
        var now = database.Clock.UtcNow;
        await GrantAsync(user, TestDatabase.Volt, now, now.AddHours(1), kind: GrantKind.Implementer);
        Assert.Empty(await ValidAsync(user));
        await ChangeAsync(db => db.Implementers.Add(new Implementer { UserId = user }));
        Assert.Single(await ValidAsync(user));
        await using (var scope = database.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<TenancyContext>().Implementers.Where(i => i.UserId == user)
                .ExecuteUpdateAsync(s => s.SetProperty(i => i.State, ImplementerState.Stopped));
        }

        Assert.Empty(await ValidAsync(user));
    }

    private RecordId NewId() => database.Services.GetRequiredService<IRecordIdMaker>().Next();

    private async Task<IReadOnlyList<GrantInfo>> ValidAsync(RecordId user)
    {
        await using var scope = database.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IAccessGrants>().ValidAsync(user);
    }

    private async Task GrantAsync(RecordId user, string company, DateTime from, DateTime to, bool readOnly = false, GrantKind kind = GrantKind.Support)
    {
        var tenant = await database.TenantIdAsync(company);
        await ChangeAsync(db => db.Grants.Add(new AccessGrant
        {
            Id = NewId(), UserId = user, TenantId = tenant, Kind = kind, Area = GrantArea.Production, ReadOnly = readOnly,
            StartsAt = from, EndsAt = to, Reason = "تجربة", GrantedBy = new RecordId(1), State = GrantState.Active,
        }));
    }

    private async Task ChangeAsync(Action<TenancyContext> change)
    {
        await using var scope = database.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TenancyContext>();
        change(db);
        await db.SaveChangesAsync();
    }
}
