using System.Net.Http.Json;
using System.Text.Json;
using Erp.Customization.Contracts;
using Erp.Platform.Context;
using Erp.TestKits;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Customization.IntegrationTests;

/// <summary>T038: the four calls of /api/app/config-items.</summary>
public sealed class ConfigItemApiTests(TestDatabase database)
{
    private const string Items = "/api/app/config-items/test_note";

    [Fact]
    public async Task From_a_draft_to_a_published_item_and_back_to_an_old_version()
    {
        var owner = await OwnerAsync();
        var draft = await PutAsync(owner, "api-life", "1");
        Assert.Equal(200, draft.Status);
        Assert.Equal(("active", JsonValueKind.Null, "1"), (Text(draft, "state"), draft.Body.GetProperty("published").ValueKind, Shown(draft, "draft")));

        var first = await PublishAsync(owner, "api-life", new { reason = "أول نشر", version = Text(draft, "version") });
        Assert.Equal((200, "1", JsonValueKind.Null), (first.Status, Shown(first, "published"), first.Body.GetProperty("draft").ValueKind));
        await PutAsync(owner, "api-life", "2", Text(first, "version"));
        var second = await PublishAsync(owner, "api-life", new { reason = "تعديل" });
        Assert.Equal("2", Shown(second, "published"));

        var old = await owner.GetAsync($"{Items}/api-life?versionNo=1");
        Assert.Equal(("1", Text(second, "version")), (Shown(old, "published"), Text(old, "version")));
        Assert.Equal((404, "not_found"), Result(await owner.GetAsync($"{Items}/api-life?versionNo=9")));

        var restored = await PublishAsync(owner, "api-life", new { reason = "رجوع", restoresVersionNo = 1 });
        Assert.Equal((200, "1"), (restored.Status, Shown(restored, "published")));
        var lines = restored.Body.GetProperty("versions").EnumerateArray().ToList();
        Assert.Equal([3, 2, 1], lines.Select(l => l.GetProperty("versionNo").GetInt32()));
        Assert.Equal("رجوع", lines[0].GetProperty("reason").GetString());
        Assert.False(string.IsNullOrEmpty(lines[0].GetProperty("author").GetString()));
        Assert.Equal(0, restored.Body.GetProperty("usedCount").GetInt32());
    }

    [Fact]
    public async Task The_list_shows_drafts_and_archived_items_too()
    {
        var owner = await OwnerAsync();
        await PutAsync(owner, "list-draft", "1");
        await using (var scope = await database.InAsync(TestDatabase.Volt))
        {
            var items = scope.ServiceProvider.GetRequiredService<IConfigItems>();
            await items.ApplyAsync(NoteType.Kind, "list-gone", NoteType.Body("1"), "تجربة");
            await items.ArchiveAsync(NoteType.Kind, "list-gone", "تجربة");
        }

        await using (var scope = await database.InAsync(TestDatabase.Neighbour))
        {
            await scope.ServiceProvider.GetRequiredService<IConfigItems>().ApplyAsync(NoteType.Kind, "list-neighbour", NoteType.Body("1"), "تجربة");
        }

        var list = (await owner.GetAsync(Items)).Body.EnumerateArray().ToDictionary(i => i.GetProperty("key").GetString()!);
        Assert.Equal(JsonValueKind.Object, list["list-draft"].GetProperty("draft").ValueKind);
        Assert.Equal("archived", list["list-gone"].GetProperty("state").GetString());
        Assert.DoesNotContain("list-neighbour", list.Keys);
        Assert.Equal((404, "not_found"), Result(await owner.GetAsync($"{Items}/list-neighbour")));
    }

    [Fact]
    public async Task Nobody_saves_over_what_they_did_not_see()
    {
        var owner = await OwnerAsync();
        var seen = Text(await PutAsync(owner, "seen", "1"), "version");
        Assert.Equal((409, "changed_by_other"), Result(await PutAsync(owner, "seen", "2")));
        var changed = Text(await PutAsync(owner, "seen", "2", seen), "version");
        Assert.Equal((409, "changed_by_other"), Result(await PublishAsync(owner, "seen", new { reason = "نشر", version = seen })));
        Assert.Equal(200, (await PublishAsync(owner, "seen", new { reason = "نشر", version = changed })).Status);

        // The person still looks at the draft, and someone published it.
        Assert.Equal((409, "changed_by_other"), Result(await PutAsync(owner, "seen", "3", seen)));
    }

    [Fact]
    public async Task A_draft_stops_a_restore()
    {
        var owner = await OwnerAsync();
        await PutAsync(owner, "keep", "1");
        await PublishAsync(owner, "keep", new { reason = "نشر" });
        await PutAsync(owner, "keep", "work of a person");
        var refused = await PublishAsync(owner, "keep", new { reason = "رجوع", restoresVersionNo = 1 });
        Assert.Equal((422, "draft_exists"), (refused.Status, refused.Body.GetProperty("fields").GetProperty("restoresVersionNo").GetString()));
        Assert.Equal("work of a person", Shown(await owner.GetAsync($"{Items}/keep"), "draft"));
    }

    [Fact]
    public async Task Two_people_who_start_the_same_item_at_once_make_one_draft()
    {
        var owner = await OwnerAsync();
        for (var round = 0; round < 5; round++)
        {
            var answers = await Task.WhenAll(Enumerable.Range(0, 4).Select(i => PutAsync(owner, $"at-once-{round}", $"{i}")));
            Assert.Equal([200, 409, 409, 409], answers.Select(a => a.Status).Order());
            var published = await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => PublishAsync(owner, $"at-once-{round}", new { reason = "نشر" })));
            Assert.Equal([200, 404, 404], published.Select(a => a.Status).Order());
        }
    }

    [Fact]
    public async Task Wrong_input_gets_an_answer_that_helps()
    {
        var owner = await OwnerAsync();
        var arabic = await PutAsync(owner, "wrong", "");
        Assert.Equal((422, "اكتب النص"), (arabic.Status, arabic.Body.GetProperty("fields").GetProperty("text").GetString()));
        var english = await owner.SendAsync(new HttpRequestMessage(HttpMethod.Put, $"{Items}/wrong") { Content = JsonContent.Create(new { body = new { text = "" } }), Headers = { { "Accept-Language", "en" } } });
        Assert.Equal("Write the text", english.Body.GetProperty("fields").GetProperty("text").GetString());

        Assert.Equal((422, "not_valid"), Result(await owner.SendAsync(new HttpRequestMessage(HttpMethod.Put, $"{Items}/wrong") { Content = JsonContent.Create(new { }) })));
        foreach (var key in new[] { "UPPER", "has space", "عربي", new string('a', 101), "-start" })
        {
            Assert.Equal((422, "not_valid"), Result(await PutAsync(owner, Uri.EscapeDataString(key), "1")));
        }

        Assert.Equal((404, "not_found"), Result(await owner.GetAsync("/api/app/config-items/no_such_type")));
        Assert.Equal((404, "not_found"), Result(await PublishAsync(owner, "not-there", new { reason = "نشر" })));
        Assert.Equal((422, "reason_needed"), Result(await PublishAsync(owner, "not-there", new { })));
        Assert.Equal((422, "not_valid"), Result(await PublishAsync(owner, "not-there", new { reason = new string('س', 1001) })));
        Assert.Equal((422, "phone_in_reason"), await PhoneAsync(owner));
    }

    [Fact]
    public async Task Each_step_needs_its_permission()
    {
        var owner = await OwnerAsync();
        await PutAsync(owner, "right", "1");
        async Task RefusedAsync(string action, Func<Task<Answer>> call)
        {
            database.Permissions.Deny($"config_item.test_note.{action}");
            try
            {
                Assert.Equal((403, "not_allowed"), Result(await call()));
            }
            finally
            {
                database.Permissions.Allow($"config_item.test_note.{action}");
            }
        }

        await RefusedAsync("view", () => owner.GetAsync(Items));
        await RefusedAsync("view", () => owner.GetAsync($"{Items}/right"));
        await RefusedAsync("edit", () => PutAsync(owner, "right", "2"));
        await RefusedAsync("publish", () => PublishAsync(owner, "right", new { reason = "نشر" }));
    }

    [Fact]
    public async Task Until_there_are_roles_only_the_platforms_own_people_have_permissions()
    {
        static async Task<bool> CanAsync(bool isPlatform, ActorKind kind)
        {
            var call = new CallContext();
            call.Enter(new CompanyPlace(1, "x", "shared", false, isPlatform), kind);
            return await new PlatformMembersOnly(call).CanAsync("anything.edit");
        }

        Assert.True(await CanAsync(isPlatform: true, ActorKind.User));
        Assert.False(await CanAsync(isPlatform: false, ActorKind.User));
        Assert.False(await CanAsync(isPlatform: false, ActorKind.Implementer));
        Assert.False(await CanAsync(isPlatform: true, ActorKind.System));
        Assert.False(await new PlatformMembersOnly(new CallContext()).CanAsync("anything.edit"));
    }

    private static async Task<(int, string?)> PhoneAsync(Browser owner)
    {
        await PutAsync(owner, "phone", "1");
        return Result(await PublishAsync(owner, "phone", new { reason = "العميل 01012345678 طلب" }));
    }

    private async Task<Browser> OwnerAsync()
    {
        var api = await database.StartApiAsync();
        var browser = await api.SignInAsync(database.User(TestDatabase.Volt));
        browser.Company = TestDatabase.Volt;
        return browser;
    }

    private static Task<Answer> PutAsync(Browser browser, string key, string text, string? version = null) =>
        browser.SendAsync(new HttpRequestMessage(HttpMethod.Put, $"{Items}/{key}") { Content = JsonContent.Create(new { body = new { text }, version }) });

    private static Task<Answer> PublishAsync(Browser browser, string key, object body) => browser.PostAsync($"{Items}/{key}/publish", body);

    private static (int, string?) Result(Answer answer) => (answer.Status, answer.Code);

    private static string? Text(Answer answer, string name) => answer.Body.GetProperty(name).GetString();

    private static string? Shown(Answer answer, string part) => answer.Body.GetProperty(part).GetProperty("body").GetProperty("text").GetString();
}
