using Erp.Access.Contracts;
using Erp.Access.Data.Platform;
using Erp.Access.SignIn;
using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Erp.Tenancy.Contracts;
using Erp.Tenancy.Data;
using Erp.Tenancy.Data.Access;
using Erp.TestKits;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Access.IntegrationTests;

/// <summary>T034, T036: passwords, sessions that end at once, the second factor, and access by a grant.</summary>
public sealed class SignInTests(TestDatabase database)
{
    [Fact]
    public async Task The_cookie_is_protected_and_the_database_never_holds_the_key()
    {
        var api = await StartAsync();
        var browser = api.NewBrowser();
        var user = database.User(TestDatabase.Volt);
        var answer = await browser.PostAsync("/api/auth/sign-in", new { login = " OWNER@volt.test ", password = user.Password });

        Assert.Equal("done", answer.Body.GetProperty("next").GetString());
        Assert.Null(answer.Body.GetProperty("key").GetString());
        var cookie = Assert.Single(answer.Raw.Headers.GetValues("Set-Cookie"));
        Assert.All(["httponly", "secure", "samesite=strict", "path=/"], part => Assert.Contains(part, cookie, StringComparison.OrdinalIgnoreCase));
        await using var admin = await database.AsAdminAsync("platform");
        Assert.Equal(0, await admin.AskAsync($"select count(*) from plat.[Session] where KeyHash = '{browser.Cookie}'"));

        var companies = (await browser.GetAsync("/api/me/companies")).Body;
        Assert.All(companies.EnumerateArray(), c => Assert.Equal("Africa/Cairo", c.GetProperty("timeZone").GetString()));
        var only = Assert.Single(companies.EnumerateArray());
        Assert.Equal(("volt", "member", "production"), (only.GetProperty("code").GetString(), only.GetProperty("way").GetString(), only.GetProperty("environment").GetString()));
    }

    [Fact]
    public async Task Everyone_sees_the_status_of_the_company_and_only_the_owner_sees_why()
    {
        var api = await StartAsync();
        var (owner, ownerId) = await NewMemberAsync(api, TestDatabase.Neighbour);
        var (member, _) = await NewMemberAsync(api, TestDatabase.Neighbour);
        var tenant = await database.TenantIdAsync(TestDatabase.Neighbour);
        Task SetAsync(TenantStatus status, string? reason, RecordId? ownerOf) => ChangeAsync(db => db.Tenants.Where(t => t.Id == tenant)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.Status, status).SetProperty(t => t.StatusReason, reason).SetProperty(t => t.OwnerUserId, ownerOf)));
        async Task<(string?, string?, bool)> SeenAsync(Browser browser)
        {
            var company = Assert.Single((await browser.GetAsync("/api/me/companies")).Body.EnumerateArray());
            browser.Company = TestDatabase.Neighbour;
            var readOnly = (await browser.GetAsync("/api/app/test")).Body.GetProperty("readOnly").GetBoolean();
            return (company.GetProperty("status").GetString(), company.GetProperty("statusReason").GetString(), readOnly);
        }

        try
        {
            Assert.Equal(("active", null, false), await SeenAsync(owner));
            await SetAsync(TenantStatus.UnderReview, "حالة 92", ownerId);
            Assert.Equal(("under_review", "حالة 92", false), await SeenAsync(owner));
            Assert.Equal(("under_review", null, false), await SeenAsync(member));
            await SetAsync(TenantStatus.Closed, "بطلب الشركة", ownerId);
            Assert.Equal(("closed", "بطلب الشركة", true), await SeenAsync(owner));
            Assert.Equal(("closed", null, true), await SeenAsync(member));
        }
        finally
        {
            await SetAsync(TenantStatus.Active, null, null);
        }
    }

    [Fact]
    public async Task Wrong_details_give_one_answer_and_then_a_wait()
    {
        var browser = (await StartAsync()).NewBrowser();
        var login = $"nobody-{Guid.NewGuid():N}@example.test";
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal((401, "sign_in_failed"), Result(await browser.PostAsync("/api/auth/sign-in", new { login, password = "wrong wrong" })));
        }

        Assert.Equal((429, "too_many_tries"), Result(await browser.PostAsync("/api/auth/sign-in", new { login, password = "wrong wrong" })));
        Assert.Equal((401, "sign_in_failed"), Result(await browser.PostAsync("/api/auth/sign-in", new { login = database.User(TestDatabase.Volt).Login, password = "wrong wrong" })));
        database.Clock.Add(TimeSpan.FromMinutes(16));
        Assert.Equal(401, (await browser.PostAsync("/api/auth/sign-in", new { login, password = "wrong wrong" })).Status);
        Assert.Equal((422, "not_valid"), Result(await browser.PostAsync("/api/auth/sign-in", new { login })));
    }

    [Fact]
    public async Task Signing_out_ending_all_and_disabling_work_on_the_next_call()
    {
        var api = await StartAsync();
        var user = database.User(TestDatabase.StyleCorner);
        var (one, two, three) = (await api.SignInAsync(user), await api.SignInAsync(user), await api.SignInAsync(user));
        var stolen = one.Cookie;
        Assert.Equal(204, (await one.PostAsync("/api/auth/sign-out")).Status);
        one.Cookie = stolen;
        Assert.Equal(401, (await one.GetAsync("/api/me/companies")).Status);
        Assert.Equal(200, (await two.GetAsync("/api/me/companies")).Status);

        var id = await UserIdAsync(user.Login);
        await using (var scope = database.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<ISessions>().EndAllAsync(id, "test");
        }

        Assert.Equal(401, (await two.GetAsync("/api/me/companies")).Status);
        Assert.Equal(401, (await three.GetAsync("/api/me/companies")).Status);

        var four = await api.SignInAsync(user);
        await SetStateAsync(id, UserState.Disabled);
        Assert.Equal(401, (await four.GetAsync("/api/me/companies")).Status);
        await SetStateAsync(id, UserState.Active);
    }

    [Fact]
    public async Task A_session_ends_after_a_time_without_use_and_never_lives_past_its_longest_time()
    {
        var api = await StartAsync();
        var idle = await api.SignInAsync(database.User(TestDatabase.Volt));
        database.Clock.Add(TimeSpan.FromHours(13));
        Assert.Equal(401, (await idle.GetAsync("/api/me/companies")).Status);

        var busy = await api.SignInAsync(database.User(TestDatabase.Volt));
        for (var i = 0; i < 16; i++)
        {
            database.Clock.Add(TimeSpan.FromHours(10));
            Assert.Equal(200, (await busy.GetAsync("/api/me/companies")).Status);
        }

        database.Clock.Add(TimeSpan.FromHours(10));
        Assert.Equal(401, (await busy.GetAsync("/api/me/companies")).Status);
    }

    [Fact]
    public async Task A_platform_admin_needs_the_second_factor_and_a_code_works_once()
    {
        var api = await StartAsync();
        var admin = database.User(TestDatabase.PlatformCompany);
        var browser = api.NewBrowser();
        Assert.Equal("second_factor", (await browser.PostAsync("/api/auth/sign-in", new { login = admin.Login, password = admin.Password })).Body.GetProperty("next").GetString());
        var firstKey = browser.Cookie;
        Assert.Equal((401, "second_factor_needed"), Result(await browser.GetAsync("/api/me/companies")));
        Assert.Equal((401, "second_factor_needed"), Result(await browser.GetAsync("/api/admin/test")));
        Assert.Equal((403, "not_allowed"), Result(await browser.PostAsync("/api/auth/second-factor/setup"))); // The password alone cannot replace it.

        database.Clock.Add(TimeSpan.FromSeconds(60));
        var code = OneTimeCode.At(OneTimeCode.Bytes(admin.SecondFactor!), database.Clock.UtcNow);
        Assert.Equal(401, (await browser.PostAsync("/api/auth/second-factor", new { code = code == "000000" ? "111111" : "000000" })).Status);
        Assert.Equal(200, (await browser.PostAsync("/api/auth/second-factor", new { code })).Status);
        Assert.NotEqual(firstKey, browser.Cookie);
        Assert.Equal(200, (await browser.GetAsync("/api/admin/test")).Status);

        var second = api.NewBrowser();
        await second.PostAsync("/api/auth/sign-in", new { login = admin.Login, password = admin.Password });
        Assert.Equal((401, "sign_in_failed"), Result(await second.PostAsync("/api/auth/second-factor", new { code })));
    }

    [Fact]
    public async Task A_new_admin_sets_the_password_and_then_the_second_factor()
    {
        var api = await StartAsync();
        var email = $"new-{Guid.NewGuid():N}@example.test";
        var code = await InviteAsync(email, TestDatabase.PlatformCompany);
        var browser = api.NewBrowser();
        Assert.Equal((422, "not_valid"), Result(await browser.PostAsync($"/api/invitations/{code}/accept", new { password = "short" })));
        Assert.Equal(204, (await browser.PostAsync($"/api/invitations/{code}/accept", new { password = "a long password" })).Status);
        Assert.Equal((410, "expired"), Result(await browser.PostAsync($"/api/invitations/{code}/accept", new { password = "another password" })));

        Assert.Equal("set_second_factor", (await browser.PostAsync("/api/auth/sign-in", new { login = email, password = "a long password" })).Body.GetProperty("next").GetString());
        Assert.Equal((401, "second_factor_needed"), Result(await browser.GetAsync("/api/admin/test")));
        var setup = (await browser.PostAsync("/api/auth/second-factor/setup")).Body;
        Assert.StartsWith("otpauth://totp/", setup.GetProperty("uri").GetString(), StringComparison.Ordinal);
        var typed = OneTimeCode.At(OneTimeCode.Bytes(setup.GetProperty("secret").GetString()!), database.Clock.UtcNow);
        Assert.Equal(200, (await browser.PostAsync("/api/auth/second-factor", new { code = typed })).Status);
        Assert.Equal(200, (await browser.GetAsync("/api/admin/test")).Status);
    }

    [Fact]
    public async Task An_invitation_ends_and_never_changes_the_password_of_a_person_who_has_one()
    {
        var api = await StartAsync();
        var browser = api.NewBrowser();
        var late = await InviteAsync($"late-{Guid.NewGuid():N}@example.test", TestDatabase.Volt);
        var user = database.User(TestDatabase.StyleCorner);
        var forExisting = await InviteAsync(user.Login, TestDatabase.Neighbour);
        Assert.Equal((401, "sign_in_failed"), Result(await browser.PostAsync($"/api/invitations/{forExisting}/accept", new { password = "a stranger's password" })));
        Assert.Equal(204, (await browser.PostAsync($"/api/invitations/{forExisting}/accept", new { password = user.Password })).Status);
        Assert.Equal(2, (await (await api.SignInAsync(user)).GetAsync("/api/me/companies")).Body.GetArrayLength());

        database.Clock.Add(TimeSpan.FromHours(2));
        Assert.Equal((410, "expired"), Result(await browser.PostAsync($"/api/invitations/{late}/accept", new { password = "a long password" })));
        Assert.Equal((410, "expired"), Result(await browser.PostAsync("/api/invitations/not-a-code/accept", new { password = "a long password" })));
    }

    [Fact]
    public async Task A_grant_opens_one_company_and_ends_at_once()
    {
        var api = await StartAsync();
        var volt = await database.TenantIdAsync(TestDatabase.Volt);
        var (browser, userId) = await NewImplementerAsync(api);
        browser.Company = TestDatabase.Volt;
        Assert.Equal((404, "not_found"), Result(await browser.GetAsync("/api/app/test")));

        // A grant for a sandbox does not open production.
        await GrantAsync(userId, volt, GrantArea.Sandbox, readOnly: false);
        Assert.Equal(404, (await browser.GetAsync("/api/app/test")).Status);

        var grant = await GrantAsync(userId, volt, GrantArea.Production, readOnly: true);
        var seen = (await browser.GetAsync("/api/app/test")).Body;
        Assert.Equal((grant.ToString(), true, "implementer"), (seen.GetProperty("grantId").GetString(), seen.GetProperty("readOnly").GetBoolean(), seen.GetProperty("kind").GetString()));
        var company = Assert.Single((await browser.GetAsync("/api/me/companies")).Body.EnumerateArray());
        Assert.Equal("implementer", company.GetProperty("way").GetString());
        browser.Company = TestDatabase.Neighbour;
        Assert.Equal(404, (await browser.GetAsync("/api/app/test")).Status);

        browser.Company = TestDatabase.Volt;
        await EndGrantsAsync(userId);
        Assert.Equal(404, (await browser.GetAsync("/api/app/test")).Status);

        await GrantAsync(userId, volt, GrantArea.Production, readOnly: false);
        Assert.Equal(200, (await browser.GetAsync("/api/app/test")).Status);
        await ChangeAsync(db => db.Implementers.Where(i => i.UserId == userId).ExecuteUpdateAsync(s => s.SetProperty(i => i.State, ImplementerState.Stopped)));
        Assert.Equal(404, (await browser.GetAsync("/api/app/test")).Status);
    }

    [Fact]
    public async Task A_grant_that_waits_for_the_owner_opens_nothing_until_the_owner_agrees()
    {
        var api = await StartAsync();
        var (browser, userId) = await NewImplementerAsync(api);
        browser.Company = TestDatabase.Volt;
        Assert.Equal(GrantState.WaitingOwner, new AccessGrant { Reason = "تجربة" }.State);
        var grant = await GrantAsync(userId, await database.TenantIdAsync(TestDatabase.Volt), GrantArea.Production, readOnly: false, state: GrantState.WaitingOwner);
        Assert.Equal((404, "not_found"), Result(await browser.GetAsync("/api/app/test")));
        browser.Company = null;
        Assert.Empty((await browser.GetAsync("/api/me/companies")).Body.EnumerateArray());
        browser.Company = TestDatabase.Volt;

        await ChangeAsync(db => db.Grants.Where(g => g.Id == grant).ExecuteUpdateAsync(s => s.SetProperty(g => g.State, GrantState.Active)));
        Assert.Equal(200, (await browser.GetAsync("/api/app/test")).Status);
        Assert.Single((await browser.GetAsync("/api/me/companies")).Body.EnumerateArray());

        // Half an end is refused, so a grant never looks ended in one column and open in the other.
        await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() =>
            ChangeAsync(db => db.Grants.Where(g => g.Id == grant).ExecuteUpdateAsync(s => s.SetProperty(g => g.EndedAt, database.Clock.UtcNow))));
    }

    [Fact]
    public async Task A_grant_never_opens_the_platforms_own_company()
    {
        var api = await StartAsync();
        var (browser, userId) = await NewImplementerAsync(api);
        await GrantAsync(userId, await database.TenantIdAsync(TestDatabase.PlatformCompany), GrantArea.Production, readOnly: false);
        browser.Company = TestDatabase.PlatformCompany;
        Assert.Equal(404, (await browser.GetAsync("/api/app/test")).Status);
        Assert.Equal((403, "not_allowed"), Result(await browser.GetAsync("/api/admin/test")));
    }

    [Fact]
    public async Task A_person_who_gets_a_grant_with_an_open_session_must_give_the_second_factor()
    {
        var api = await StartAsync();
        var owner = await api.SignInAsync(database.User(TestDatabase.Volt));
        var id = await UserIdAsync(database.User(TestDatabase.Volt).Login);
        await GrantAsync(id, await database.TenantIdAsync(TestDatabase.StyleCorner), GrantArea.Production, readOnly: true, GrantKind.Support);
        owner.Company = TestDatabase.StyleCorner;
        Assert.Equal((401, "second_factor_needed"), Result(await owner.GetAsync("/api/app/test")));
        owner.Company = TestDatabase.Volt;
        Assert.Equal(200, (await owner.GetAsync("/api/app/test")).Status);
        await EndGrantsAsync(id);
    }

    [Fact]
    public async Task The_agent_app_gets_a_key_for_one_company()
    {
        var api = await StartAsync();
        var user = database.User(TestDatabase.Volt);
        var app = api.NewBrowser();
        Assert.Equal((401, "sign_in_failed"), Result(await app.PostAsync("/api/auth/sign-in", new { login = user.Login, password = user.Password, companyCode = "stylecorner" })));
        var answer = await app.PostAsync("/api/auth/sign-in", new { login = user.Login, password = user.Password, companyCode = "volt" });
        Assert.False(answer.Raw.Headers.Contains("Set-Cookie"));

        async Task<int> CallAsync(string company)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/app/test");
            request.Headers.Add("Authorization", $"Bearer {answer.Body.GetProperty("key").GetString()}");
            request.Headers.Add("X-Tenant", company);
            return (await app.SendAsync(request)).Status;
        }

        Assert.Equal(200, await CallAsync(TestDatabase.Volt));
        Assert.Equal(404, await CallAsync(TestDatabase.StyleCorner));
    }

    [Fact]
    public void The_code_follows_the_standard()
    {
        // RFC 6238, appendix B, SHA-1, last six digits.
        var secret = "12345678901234567890"u8.ToArray();
        Assert.Equal("287082", OneTimeCode.At(secret, DateTime.UnixEpoch.AddSeconds(59)));
        Assert.Equal("081804", OneTimeCode.At(secret, DateTime.UnixEpoch.AddSeconds(1111111109)));
        Assert.Equal("GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ", OneTimeCode.Text(secret));
        Assert.Equal(secret, OneTimeCode.Bytes(OneTimeCode.Text(secret)));
    }

    private Task<TestApi> StartAsync() => database.StartApiAsync(routes =>
    {
        routes.MapGet("/api/app/test", (Erp.Platform.Context.CallContext call) => Results.Ok(new { call.GrantId, call.ReadOnly, kind = call.ActorKind }));
        routes.MapGet("/api/admin/test", () => Results.Ok());
    });

    private async Task<string> InviteAsync(string email, string company)
    {
        await using var scope = database.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<InvitationService>()
            .InviteAsync(new NewPerson("شخص جديد", email, null), await database.TenantIdAsync(company), null, TimeSpan.FromHours(1));
    }

    /// <summary>A person with no company of their own, who signed in with a second factor.</summary>
    private async Task<(Browser Browser, RecordId UserId)> NewMemberAsync(TestApi api, string company)
    {
        var email = $"member-{Guid.NewGuid():N}@example.test";
        var code = await InviteAsync(email, company);
        var browser = api.NewBrowser();
        Assert.Equal(204, (await browser.PostAsync($"/api/invitations/{code}/accept", new { password = "a long password" })).Status);
        Assert.Equal(200, (await browser.PostAsync("/api/auth/sign-in", new { login = email, password = "a long password" })).Status);
        return (browser, await UserIdAsync(email));
    }

    private async Task<(Browser Browser, RecordId UserId)> NewImplementerAsync(TestApi api)
    {
        var email = $"implementer-{Guid.NewGuid():N}@example.test";
        var code = await InviteAsync(email, TestDatabase.Neighbour);
        var browser = api.NewBrowser();
        await browser.PostAsync($"/api/invitations/{code}/accept", new { password = "a long password" });
        var id = await UserIdAsync(email);
        await using (var scope = database.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<PeopleContext>().Memberships.Where(m => m.UserId == id).ExecuteDeleteAsync();
        }

        await ChangeAsync(async db =>
        {
            db.Implementers.Add(new Implementer { UserId = id });
            await db.SaveChangesAsync();
        });
        Assert.Equal("set_second_factor", (await browser.PostAsync("/api/auth/sign-in", new { login = email, password = "a long password" })).Body.GetProperty("next").GetString());
        var secret = (await browser.PostAsync("/api/auth/second-factor/setup")).Body.GetProperty("secret").GetString()!;
        Assert.Equal(200, (await browser.PostAsync("/api/auth/second-factor", new { code = OneTimeCode.At(OneTimeCode.Bytes(secret), database.Clock.UtcNow) })).Status);
        return (browser, id);
    }

    private async Task<RecordId> GrantAsync(RecordId userId, int tenantId, GrantArea area, bool readOnly, GrantKind kind = GrantKind.Implementer, GrantState state = GrantState.Active)
    {
        var id = database.Services.GetRequiredService<IRecordIdMaker>().Next();
        await ChangeAsync(async db =>
        {
            db.Grants.Add(new AccessGrant
            {
                Id = id, UserId = userId, TenantId = tenantId, Kind = kind, Area = area, ReadOnly = readOnly, State = state,
                StartsAt = database.Clock.UtcNow.AddMinutes(-1), EndsAt = database.Clock.UtcNow.AddHours(8), Reason = "تجربة", GrantedBy = userId,
            });
            await db.SaveChangesAsync();
        });
        return id;
    }

    private Task EndGrantsAsync(RecordId userId) => ChangeAsync(db => db.Grants.Where(g => g.UserId == userId)
        .ExecuteUpdateAsync(s => s.SetProperty(g => g.State, GrantState.Ended).SetProperty(g => g.EndedAt, database.Clock.UtcNow)));

    private async Task ChangeAsync(Func<TenancyContext, Task> change)
    {
        await using var scope = database.Services.CreateAsyncScope();
        await change(scope.ServiceProvider.GetRequiredService<TenancyContext>());
    }

    private async Task<RecordId> UserIdAsync(string email)
    {
        await using var scope = database.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<PeopleContext>().Users.Where(u => u.Email == email).Select(u => u.Id).SingleAsync();
    }

    private async Task SetStateAsync(RecordId id, UserState state)
    {
        await using var scope = database.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PeopleContext>();
        (await db.Users.SingleAsync(u => u.Id == id)).State = state;
        await db.SaveChangesAsync();
    }

    private static (int Status, string? Code) Result(Answer answer) => (answer.Status, answer.Code);
}
