using System.Net.Http.Json;
using System.Text;
using Erp.Customization.Contracts;
using Erp.Kernel.Errors;
using Erp.Platform.Context;
using Erp.Platform.Events;
using Erp.Platform.Http;
using Erp.TestKits;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform.IntegrationTests;

/// <summary>T037: one shape of an error, a call that runs once, and the settings number on every answer.</summary>
public sealed class ApiTests(TestDatabase database)
{
    private sealed record NoteInput(string Text);

    private static int _runs;

    private static void Routes(IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/app/test-once", async (NoteInput input, IConfigItems items) =>
        {
            Interlocked.Increment(ref _runs);
            await Task.Delay(100);
            var saved = await items.ApplyAsync(NoteType.Kind, $"once-{Guid.NewGuid():N}", NoteType.Body(input.Text), "تجربة");
            return TypedResults.Created((string?)null, new { saved.ItemId });
        }).OnlyOnce();
        routes.MapPost("/api/app/test-personal", () =>
        {
            Interlocked.Increment(ref _runs);
            return TypedResults.Ok(new { Phone = "01012345678" });
        }).OnlyOnce();
        routes.MapPost("/api/app/test-draft/{key}", async (string key, string? version, NoteInput input, IConfigItems items) =>
            await items.SaveDraftAsync(NoteType.Kind, key, NoteType.Body(input.Text), version) is var saved ? Results.Ok(new { version = saved.RowVersion }) : null);
        routes.MapGet("/api/app/test-fault", (HttpContext _) => { throw new InvalidOperationException("secret inside"); });
    }

    [Fact]
    public async Task The_same_key_runs_once_and_gives_the_same_answer()
    {
        var owner = await OwnerAsync();
        _runs = 0;
        var key = Guid.NewGuid().ToString();
        var answers = await Task.WhenAll(OnceAsync(owner, key, "a"), OnceAsync(owner, key, "a"));
        var again = await OnceAsync(owner, key, "a");

        Assert.Equal(1, _runs);
        Assert.All([.. answers, again], a => Assert.Equal((201, again.Body.GetRawText()), (a.Status, a.Body.GetRawText())));
        Assert.Equal((422, "not_valid"), Result(await OnceAsync(owner, key, "other data")));
        Assert.Equal((400, "idempotency_key_needed"), Result(await OnceAsync(owner, null, "a")));
    }

    [Fact]
    public async Task An_answer_with_a_text_that_is_not_marked_is_not_saved()
    {
        var owner = await OwnerAsync();
        var key = Guid.NewGuid().ToString();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/app/test-personal");
        request.Headers.Add(Idempotency.Header, key);
        Assert.Equal((500, "unexpected"), Result(await owner.SendAsync(request)));

        await using var scope = await database.InAsync(TestDatabase.Volt);
        Assert.False(await scope.ServiceProvider.GetRequiredService<EventContext>().Calls.AnyAsync(c => c.Key == key));
    }

    [Fact]
    public async Task A_saved_answer_goes_after_three_days_and_a_newer_one_stays()
    {
        var owner = await OwnerAsync();
        string old = Guid.NewGuid().ToString(), fresh = Guid.NewGuid().ToString();
        await OnceAsync(owner, old, "a");
        await OnceAsync(owner, fresh, "a");
        await using var scope = await database.InAsync(TestDatabase.Volt);
        var db = scope.ServiceProvider.GetRequiredService<EventContext>();
        await using (var admin = await database.AsAdminAsync("shared"))
        {
            await admin.EnterAsync(await database.TenantIdAsync(TestDatabase.Volt));
            await admin.AskAsync($"update evt.IdempotentCall set CreatedAt = dateadd(day, -4, CreatedAt) where [Key] = '{old}'");
        }

        var company = (await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindAsync(TestDatabase.Volt, default))!;
        await ActivatorUtilities.CreateInstance<ForgetOldAnswersJob>(scope.ServiceProvider).RunAsync(company, default);
        Assert.Equal([fresh], await db.Calls.Where(c => c.Key == old || c.Key == fresh).Select(c => c.Key).ToListAsync());
    }

    [Fact]
    public async Task A_refused_call_leaves_its_key_free()
    {
        var owner = await OwnerAsync();
        var key = Guid.NewGuid().ToString();
        Assert.Equal((422, "not_valid"), Result(await OnceAsync(owner, key, "")));
        Assert.Equal(201, (await OnceAsync(owner, key, "corrected")).Status);
    }

    [Fact]
    public async Task The_second_save_is_refused_with_the_name_and_time_of_the_first()
    {
        var owner = await OwnerAsync();
        var path = $"/api/app/test-draft/two-people-{Guid.NewGuid():N}";
        var seen = (await owner.PostAsync(path, new { text = "1" })).Body.GetProperty("version").GetString()!;
        Assert.Equal(200, (await owner.PostAsync($"{path}?version={Uri.EscapeDataString(seen)}", new { text = "2" })).Status);

        var late = await owner.PostAsync($"{path}?version={Uri.EscapeDataString(seen)}", new { text = "3" });
        Assert.Equal((409, "changed_by_other"), Result(late));
        Assert.Equal("صاحب فولت", late.Body.GetProperty("changedBy").GetString());
        Assert.EndsWith("Z", late.Body.GetProperty("changedAt").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Every_error_has_one_shape_and_a_fault_tells_no_secret()
    {
        var owner = await OwnerAsync();
        var fault = await owner.GetAsync("/api/app/test-fault");
        Assert.Equal((500, "unexpected"), Result(fault));
        Assert.DoesNotContain("secret", fault.Body.GetRawText(), StringComparison.Ordinal);
        Assert.Equal("application/problem+json", fault.Raw.Content.Headers.ContentType!.MediaType);
        Assert.Equal((404, "not_found"), Result(await owner.GetAsync("/api/app/nothing-here")));

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/app/test-draft/x") { Content = new StringContent("{ not json", Encoding.UTF8, "application/json") };
        Assert.Equal((422, "not_valid"), Result(await owner.SendAsync(request)));

        var english = new HttpRequestMessage(HttpMethod.Get, "/api/app/nothing-here");
        english.Headers.Add("Accept-Language", "en");
        Assert.Equal(ErrorCode.NotFound.TitleEn, (await owner.SendAsync(english)).Body.GetProperty("title").GetString());
        Assert.All([fault.Raw, (await owner.GetAsync("/api/me/companies")).Raw], r => Assert.True(r.Headers.Contains("X-Config-Version")));
    }

    [Fact]
    public async Task Another_site_cannot_use_the_cookie()
    {
        var owner = await OwnerAsync();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/app/test-draft/x") { Content = JsonContent.Create(new { text = "1" }) };
        request.Headers.Add("Sec-Fetch-Site", "cross-site");
        Assert.Equal((403, "not_allowed"), Result(await owner.SendAsync(request)));
    }

    private async Task<Browser> OwnerAsync()
    {
        var owner = await (await database.StartApiAsync(Routes)).SignInAsync(database.User(TestDatabase.Volt));
        owner.Company = TestDatabase.Volt;
        return owner;
    }

    private static Task<Answer> OnceAsync(Browser browser, string? key, string text)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/app/test-once") { Content = JsonContent.Create(new { text }) };
        if (key is not null)
        {
            request.Headers.Add(Idempotency.Header, key);
        }

        return browser.SendAsync(request);
    }

    private static (int Status, string? Code) Result(Answer answer) => (answer.Status, answer.Code);
}
