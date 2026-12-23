using System.Text.Json;
using Erp.Customization.Contracts;
using Erp.Customization.Items;
using Erp.Kernel.Errors;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.Tenancy.Data;
using Erp.TestKits;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform.IntegrationTests;

/// <summary>T013, quickstart 3: a company cannot reach another one through the API, through EF, or with SQL written by hand.</summary>
public sealed class CompanyWallsTests(TestDatabase database)
{
    [Fact]
    public async Task The_api_shows_a_company_only_to_its_people()
    {
        var mine = await AddNoteAsync(TestDatabase.Volt);
        var neighbours = await AddNoteAsync(TestDatabase.Neighbour);
        var api = await database.StartApiAsync(routes => routes.MapGet("/api/app/test-notes/{id:long}", async (long id, CustomizationContext db) =>
            await db.Items.SingleOrDefaultAsync(i => i.Id == new Kernel.Ids.RecordId(id)) is { } item ? Results.Ok(new { item.Key }) : throw new DomainException(ErrorCode.NotFound)));
        var owner = await api.SignInAsync(database.User(TestDatabase.Volt));

        owner.Company = TestDatabase.Volt;
        Assert.Equal(200, (await owner.GetAsync($"/api/app/test-notes/{mine.ItemId}")).Status);
        var others = await owner.GetAsync($"/api/app/test-notes/{neighbours.ItemId}");
        Assert.Equal((404, "not_found"), (others.Status, others.Code));

        foreach (var company in new[] { TestDatabase.Neighbour, TestDatabase.StyleCorner, TestDatabase.PlatformCompany, "no-such-company" })
        {
            owner.Company = company;
            var answer = await owner.GetAsync($"/api/app/test-notes/{neighbours.ItemId}");
            Assert.Equal((404, "not_found"), (answer.Status, answer.Code));
        }

        owner.Company = null;
        Assert.Equal("company_needed", (await owner.GetAsync($"/api/app/test-notes/{mine.ItemId}")).Code);
        Assert.Equal("not_allowed", (await owner.GetAsync("/api/admin/anything")).Code);
        Assert.Equal("not_signed_in", (await api.NewBrowser().GetAsync($"/api/app/test-notes/{mine.ItemId}")).Code);
    }

    [Theory]
    [InlineData(TestDatabase.Neighbour)]
    [InlineData(TestDatabase.StyleCorner)]
    public async Task Ef_gives_only_rows_of_the_company_of_the_call(string other)
    {
        var mine = await AddNoteAsync(TestDatabase.Volt);
        var theirs = await AddNoteAsync(other);
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var db = scope.ServiceProvider.GetRequiredService<CustomizationContext>();

        var ids = await db.Items.Select(i => i.Id).ToListAsync();
        Assert.Contains(mine.ItemId, ids);
        Assert.DoesNotContain(theirs.ItemId, ids);
        Assert.False(await db.Versions.AnyAsync(v => v.ItemId == theirs.ItemId));
        Assert.Contains("[TenantId] =", db.Items.ToQueryString(), StringComparison.Ordinal); // The first wall, and not only the second.
    }

    [Fact]
    public async Task Ef_without_its_filter_still_meets_the_wall_of_the_database()
    {
        await AddNoteAsync(TestDatabase.Volt);
        var theirs = await AddNoteAsync(TestDatabase.Neighbour);
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var db = scope.ServiceProvider.GetRequiredService<CustomizationContext>();

        // No code of the app may do this. The test proves that the second wall does not need the first.
        Assert.False(await db.Items.IgnoreQueryFilters().AnyAsync(i => i.Id == theirs.ItemId));
        Assert.Equal(0, await db.Items.IgnoreQueryFilters().Where(i => i.Id == theirs.ItemId).ExecuteDeleteAsync());
    }

    [Fact]
    public async Task Sql_written_by_hand_reads_and_writes_only_one_company()
    {
        await AddNoteAsync(TestDatabase.Volt);
        var theirs = await AddNoteAsync(TestDatabase.Neighbour);
        var (volt, neighbour) = (await database.TenantIdAsync(TestDatabase.Volt), await database.TenantIdAsync(TestDatabase.Neighbour));
        await using var db = await database.AsAppAsync("shared");

        // Before the connection has a company, there is nothing at all.
        Assert.Equal(0, await db.AskAsync("select count(*) from cfg.ConfigItem"));

        await db.EnterAsync(volt);
        Assert.Equal(volt, await db.AskAsync("select min(TenantId) from cfg.ConfigItem"));
        Assert.Equal(volt, await db.AskAsync("select max(TenantId) from cfg.ConfigItem"));
        Assert.Equal(0, await db.AskAsync($"select count(*) from cfg.ConfigItem where Id = {theirs.ItemId}"));
        Assert.Equal(0, await db.AskAsync($"update cfg.ConfigItem set State = 'Archived' where Id = {theirs.ItemId}; select @@rowcount"));
        Assert.Equal(0, await db.AskAsync($"delete cfg.ConfigItemVersion where ItemId = {theirs.ItemId}; select @@rowcount"));

        // 33504: the row does not pass the block rule of the security policy.
        var insert = await Assert.ThrowsAsync<SqlException>(() => db.AskAsync(
            $"insert cfg.ConfigItem (TenantId, Id, Type, [Key], State, CreatedAt, ChangedAt) values ({neighbour}, 77, 'test_note', 'planted', 'Active', sysutcdatetime(), sysutcdatetime())"));
        Assert.Equal(33504, insert.Number);
        var move = await Assert.ThrowsAsync<SqlException>(() => db.AskAsync($"update cfg.ConfigItemVersion set TenantId = {neighbour}"));
        Assert.Contains(move.Number, new[] { 33504, 547 });

        // 15664: the company on the connection is read only.
        Assert.Equal(15664, (await Assert.ThrowsAsync<SqlException>(() => db.EnterAsync(neighbour))).Number);
    }

    [Fact]
    public async Task The_apps_user_cannot_open_the_wall()
    {
        await using var db = await database.AsAppAsync("shared");
        await Assert.ThrowsAsync<SqlException>(() => db.AskAsync("alter security policy sec.cfgConfigItem with (state = off)"));
        await Assert.ThrowsAsync<SqlException>(() => db.AskAsync("drop security policy sec.cfgConfigItem"));
        await Assert.ThrowsAsync<SqlException>(() => db.AskAsync("execute as user = 'erp_reader'"));
    }

    [Theory]
    [InlineData("shared")]
    [InlineData("stylecorner")]
    public async Task Every_company_table_is_behind_the_wall(string store)
    {
        await using var admin = await database.AsAdminAsync(store);
        Assert.Empty(await CompanyWall.OpenTablesAsync(admin));
        await admin.AskAsync("create table dbo.Forgotten (TenantId int not null, Id bigint not null)");
        Assert.Equal(["dbo.Forgotten"], await CompanyWall.OpenTablesAsync(admin));
        await admin.AskAsync("drop table dbo.Forgotten");
    }

    [Fact]
    public async Task The_reader_sees_many_companies_and_changes_nothing()
    {
        await using var db = new SqlConnection(database.Settings["Stores:Reader:shared"]);
        await db.OpenAsync();
        Assert.IsType<int>(await db.AskAsync("select count(distinct TenantId) from evt.EventDelivery"));
        await Assert.ThrowsAsync<SqlException>(() => db.AskAsync("delete evt.EventDelivery"));
        await Assert.ThrowsAsync<SqlException>(() => db.AskAsync("select count(*) from cfg.ConfigItem"));
    }

    [Fact]
    public async Task A_scope_never_moves_to_another_company()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var other = await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindAsync(TestDatabase.Neighbour);
        Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<CallContext>().Enter(other!.Place));
    }

    [Fact]
    public async Task One_change_never_covers_both_stores()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var platform = scope.ServiceProvider.GetRequiredService<TenancyContext>();
        var company = scope.ServiceProvider.GetRequiredService<CompanyStore>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => company.InTransactionAsync(async ct =>
        {
            (await platform.Tenants.SingleAsync(t => t.Code == TestDatabase.Volt, ct)).TaxRegion = "x";
            await platform.SaveChangesAsync(ct);
        }));
    }

    [Fact]
    public async Task Access_that_is_read_only_saves_nothing()
    {
        await using var scope = await database.InAsync(TestDatabase.Volt, readOnly: true);
        var items = scope.ServiceProvider.GetRequiredService<IConfigItems>();
        var refusal = await Assert.ThrowsAsync<DomainException>(() => items.SaveDraftAsync(NoteType.Kind, "read-only", NoteType.Body("x"), null));
        Assert.Equal(ErrorCode.NotAllowed, refusal.Code);
    }

    private async Task<ConfigItemInfo> AddNoteAsync(string company)
    {
        await using var scope = await database.InAsync(company);
        var body = JsonSerializer.SerializeToElement(new { text = company });
        return await scope.ServiceProvider.GetRequiredService<IConfigItems>().ApplyAsync(NoteType.Kind, $"note-{Guid.NewGuid():N}", body, "تجربة");
    }
}
