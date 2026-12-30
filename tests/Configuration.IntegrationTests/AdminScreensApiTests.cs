using System.Net.Http.Json;
using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.TestKits;
using Erp.TestKits.SampleModule;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T229: what the two admin screens ask the server for.</summary>
public sealed class AdminScreensApiTests(TestDatabase db)
{
    private static string Attempts => SampleSettings.MaxAttempts.Key;

    private async Task<Browser> AdminAsync() => await (await db.StartApiAsync()).SignInAsync(db.User(TestDatabase.PlatformCompany));

    [Fact]
    public async Task The_list_shows_every_setting_with_its_source_and_the_four_fixed_rules_last()
    {
        var admin = await AdminAsync();
        var all = await admin.GetAsync("/api/admin/settings");
        Assert.Equal(200, all.Status);
        var items = all.Body.GetProperty("items").EnumerateArray().ToList();
        var fixedRules = items.TakeLast(4).ToList();
        Assert.All(fixedRules, r => Assert.True(r.GetProperty("fixed").GetBoolean()));
        Assert.All(fixedRules, r => Assert.Equal((JsonValueKind.Null, false), (r.GetProperty("value").ValueKind, r.GetProperty("canChange").GetBoolean())));
        Assert.DoesNotContain(items.SkipLast(4), r => r.GetProperty("fixed").GetBoolean());
        var attempts = items.Single(i => Text(i, "key") == Attempts);
        Assert.Equal(("ST-063", "limit", "3", "default"), (Text(attempts, "catalogueId"), Text(attempts, "kind"), attempts.GetProperty("value").GetRawText(), Text(attempts, "source")));
        // This one starts at the market, so the platform only looks at it.
        Assert.False(attempts.GetProperty("canChange").GetBoolean());
        var groups = all.Body.GetProperty("groups").EnumerateArray().ToList();
        Assert.Equal(items.Count - 4, groups.Sum(g => g.GetProperty("count").GetInt32()));
        Assert.Contains(groups, g => g.GetProperty("name").GetProperty("en").GetString() == "Order confirmation");
    }

    [Theory]
    [InlineData("محاولات")]
    [InlineData("مُحاولات")] // Marks above the letters do not matter.
    [InlineData("st-063")]
    [InlineData("ST-٠٦٣")]
    [InlineData("delivery attempts")]
    public async Task The_search_finds_a_setting_by_what_people_type(string text)
    {
        var found = await (await AdminAsync()).GetAsync($"/api/admin/settings?q={Uri.EscapeDataString(text)}");
        Assert.Contains(found.Body.GetProperty("items").EnumerateArray(), i => Text(i, "key") == Attempts);
        Assert.Empty((await (await AdminAsync()).GetAsync("/api/admin/settings?q=zzzz")).Body.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task A_change_goes_from_the_preview_to_the_list_and_the_detail()
    {
        var company = await db.AddCompanyAsync("admin-api", "a1");
        var admin = await AdminAsync();
        object Body(string op, object? value = null) => new { items = new[] { new { op, key = Attempts, level = "company", value } }, tenantIds = new[] { $"{company}" } };
        var preview = await admin.PostAsync("/api/admin/setting-changes/preview", Body("set_value", 5));
        Assert.Equal((200, true, 1), (preview.Status, preview.Body.GetProperty("canSave").GetBoolean(), preview.Body.GetProperty("companies").GetInt32()));
        var difference = Assert.Single(preview.Body.GetProperty("differences").EnumerateArray());
        Assert.Equal(("3", "5", "company"), (difference.GetProperty("left").GetRawText(), difference.GetProperty("right").GetRawText(), Text(difference.GetProperty("after"), "source")));

        var token = Text(preview.Body, "previewToken");
        Assert.Equal((422, "reason_needed"), await RefusedAsync(admin, new { previewToken = token, reason = " " }));
        var key = Guid.NewGuid().ToString();
        var saved = await SaveAsync(admin, new { previewToken = token, reason = "طلب من الشركة" }, key);
        Assert.Equal((201, "applied"), (saved.Status, Text(saved.Body, "state")));
        // The same call again, after a lost answer, is not a second change.
        Assert.Equal(Text(saved.Body, "id"), Text((await SaveAsync(admin, new { previewToken = token, reason = "طلب من الشركة" }, key)).Body, "id"));

        var row = (await admin.GetAsync($"/api/admin/settings?level=company&scopeId={company}&ownValuesOnly=true")).Body.GetProperty("items").EnumerateArray().Single();
        Assert.Equal((Attempts, "5", "company", true), (Text(row, "key"), row.GetProperty("value").GetRawText(), Text(row, "source"), row.GetProperty("canChange").GetBoolean()));
        Assert.False(string.IsNullOrEmpty(Text(row.GetProperty("lastChange"), "by")));

        var detail = (await admin.GetAsync($"/api/admin/settings/{Attempts}?tenantId={company}")).Body;
        Assert.Equal(["default", "market", "company"], detail.GetProperty("levels").EnumerateArray().Select(l => Text(l, "level")));
        var line = Assert.Single(detail.GetProperty("history").EnumerateArray());
        Assert.Equal(("طلب من الشركة", "applied", "set_value"), (Text(line.GetProperty("setBy"), "reason"), Text(line, "state"), Text(line, "op")));

        var back = await admin.PostAsync("/api/admin/setting-changes/preview", Body("inherit"));
        Assert.Equal(("3", "default"), (After(back).GetProperty("value").GetRawText(), Text(After(back), "source")));
    }

    [Fact]
    public async Task A_planned_change_can_be_cancelled_until_it_starts()
    {
        var company = await db.AddCompanyAsync("admin-plan", "a2");
        var admin = await AdminAsync();
        var from = db.Clock.UtcNow.AddMinutes(10);
        var preview = await admin.PostAsync(
            "/api/admin/setting-changes/preview",
            new { items = new[] { new { op = "set_value", key = Attempts, level = "company", value = 6 } }, tenantIds = new[] { $"{company}" }, effectiveFrom = from });
        var saved = await SaveAsync(admin, new { previewToken = Text(preview.Body, "previewToken"), reason = "من بكرة" });
        Assert.Equal("scheduled", Text(saved.Body, "state"));
        var next = (await admin.GetAsync($"/api/admin/settings/{Attempts}?tenantId={company}")).Body.GetProperty("nextChange");
        Assert.Equal(JsonValueKind.String, next.ValueKind);
        var cancel = await admin.PostAsync($"/api/admin/setting-changes/{Text(saved.Body, "id")}/cancel?tenantId={company}", new { reason = "رجعنا فيها" });
        Assert.Equal((200, "cancelled"), (cancel.Status, Text(cancel.Body, "state")));
    }

    [Fact]
    public async Task A_new_range_names_the_companies_and_asks_what_to_do_with_them()
    {
        var company = await db.AddCompanyAsync("admin-range", "a3");
        await new Person(db).SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(8), company);
        var admin = await AdminAsync();
        var preview = await admin.PostAsync(
            "/api/admin/setting-changes/preview",
            new { items = new[] { new { op = "set_policy", key = Attempts, level = "market", scopeId = "a3", policy = new { range = new { min = 1, max = 5 } } } } });
        var outside = Assert.Single(preview.Body.GetProperty("outOfRangeCompanies").EnumerateArray());
        Assert.Equal(($"{company}", "admin-range", "8", "5"), (Text(outside, "tenantId"), Text(outside.GetProperty("name"), "ar"), outside.GetProperty("value").GetRawText(), outside.GetProperty("nearest").GetRawText()));
        var token = Text(preview.Body, "previewToken");
        Assert.Equal((422, "value_out_of_range"), await RefusedAsync(admin, new { previewToken = token, reason = "الحد الجديد" }));
        Assert.Equal(201, (await SaveAsync(admin, new { previewToken = token, reason = "الحد الجديد", outOfRange = "keep_as_exception" })).Status);
        var detail = (await admin.GetAsync($"/api/admin/settings/{Attempts}?tenantId={company}")).Body;
        Assert.True(detail.GetProperty("levels").EnumerateArray().Last().GetProperty("isRangeException").GetBoolean());
        Assert.Equal(5, detail.GetProperty("range").GetProperty("max").GetInt32());
    }

    [Fact]
    public async Task What_the_screens_cannot_ask_is_refused()
    {
        var admin = await AdminAsync();
        Assert.Equal(404, (await admin.GetAsync("/api/admin/settings/no.such_key")).Status);
        Assert.Equal(404, (await admin.GetAsync($"/api/admin/settings/{Attempts}?tenantId=999999")).Status);
        Assert.Equal(404, (await admin.GetAsync("/api/admin/settings?level=market&scopeId=nowhere")).Status);
        Assert.Equal(422, (await admin.GetAsync("/api/admin/settings?level=profile&scopeId=1")).Status);
        var many = new { items = new[] { new { op = "set_value", key = Attempts, level = "company", value = 6 } }, tenantIds = new[] { "1", "2" } };
        Assert.Equal(422, (await admin.PostAsync("/api/admin/setting-changes/preview", many)).Status);
        var places = (await admin.GetAsync("/api/admin/setting-places?q=volt")).Body;
        Assert.Equal("volt", Text(Assert.Single(places.GetProperty("companies").EnumerateArray()), "code"));
        var everyCompany = (await admin.GetAsync("/api/admin/setting-places")).Body.GetProperty("companies").EnumerateArray().ToList();
        Assert.DoesNotContain(everyCompany, c => Text(c, "code") == TestDatabase.PlatformCompany);
        Assert.Contains(places.GetProperty("markets").EnumerateArray(), m => Text(m, "code") == "eg");

        // Somebody of a company has no way in, whatever they may do inside it.
        var owner = await (await db.StartApiAsync()).SignInAsync(db.User(TestDatabase.Volt));
        Assert.True((await owner.GetAsync("/api/admin/settings")).Status is 403 or 404);
        db.Permissions.Deny("settings.view");
        try
        {
            Assert.Equal(403, (await admin.GetAsync("/api/admin/settings")).Status);
        }
        finally
        {
            db.Permissions.Allow("settings.view");
        }
    }

    private static JsonElement After(Answer preview) => preview.Body.GetProperty("differences")[0].GetProperty("after");

    private static string Text(JsonElement row, string field) => row.GetProperty(field).GetString()!;

    private static async Task<(int Status, string Code)> RefusedAsync(Browser admin, object body)
    {
        var answer = await SaveAsync(admin, body);
        return (answer.Status, Text(answer.Body, "code"));
    }

    private static Task<Answer> SaveAsync(Browser admin, object body, string? key = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/admin/setting-changes") { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key ?? Guid.NewGuid().ToString());
        return admin.SendAsync(request);
    }
}
