using System.Text.RegularExpressions;
using Erp.Access.Data.Platform;
using Erp.Access.SignIn;
using Erp.Kernel.Errors;
using Erp.Platform.Email;
using Erp.TestKits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MimeKit;

namespace Erp.Access.IntegrationTests;

/// <summary>T016: the code for a new password, and the lock after wrong passwords (FR-008, quickstart 28).</summary>
public sealed partial class ForgotPasswordTests(TestDatabase database)
{
    private const string OldPassword = "the old password";
    private const string NewPassword = "the new password";

    private static readonly (int, string?) NotRight = (410, "code_not_right");

    [Fact]
    public async Task A_code_works_once_and_a_new_password_ends_the_old_sessions()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var open = await SignInAsync(api, person, OldPassword);
        var browser = api.NewBrowser();
        var code = await AskAsync(browser, person);

        Assert.Equal(204, (await ResetAsync(browser, person, code)).Status);
        Assert.Equal(401, (await open.Browser.GetAsync("/api/me/companies")).Status);
        Assert.Equal((401, "sign_in_failed"), (await SignInAsync(api, person, OldPassword)).Result);
        Assert.Equal(200, (await SignInAsync(api, person, NewPassword)).Result.Status);
        Assert.Equal(NotRight, Result(await ResetAsync(browser, person, code, "a third password")));
        Assert.Equal(200, (await SignInAsync(api, person, NewPassword)).Result.Status);
    }

    [Fact]
    public async Task A_code_works_for_ten_minutes()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var browser = api.NewBrowser();
        var code = await AskAsync(browser, person);
        database.Clock.Add(TimeSpan.FromMinutes(10));
        Assert.Equal(NotRight, Result(await ResetAsync(browser, person, code)));

        code = await AskAsync(browser, person);
        database.Clock.Add(TimeSpan.FromMinutes(9));
        Assert.Equal(204, (await ResetAsync(browser, person, code)).Status);
    }

    [Fact]
    public async Task A_new_code_takes_the_place_of_the_one_before_it()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var browser = api.NewBrowser();
        var first = await AskAsync(browser, person);
        var second = await AskAsync(browser, person);
        if (first != second) // One time in a million they are the same.
        {
            Assert.Equal(NotRight, Result(await ResetAsync(browser, person, first)));
        }

        Assert.Equal(204, (await ResetAsync(browser, person, second)).Status);
    }

    [Fact]
    public async Task An_unknown_account_gets_the_same_answers()
    {
        var api = await database.StartApiAsync();
        var known = await NewPersonAsync(api);
        var disabled = await NewPersonAsync(api);
        await ChangeAsync(disabled, u => u.State = UserState.Disabled);
        var invited = Address();
        await InviteAsync(invited, TestDatabase.Volt);
        var unknown = Address();

        async Task<List<string>> TalkAsync(string login)
        {
            var browser = api.NewBrowser();
            var answers = new List<Answer>();
            for (var i = 0; i < 6; i++)
            {
                answers.Add(await browser.PostAsync("/api/auth/forgot-password", new { login }));
            }

            for (var i = 0; i < 6; i++)
            {
                answers.Add(await browser.PostAsync("/api/auth/reset-password", new { login, code = "not a code", password = NewPassword }));
            }

            for (var i = 0; i < 6; i++)
            {
                answers.Add(await browser.PostAsync("/api/auth/sign-in", new { login, password = "wrong wrong" }));
            }

            return [.. answers.Select(a => $"{a.Status} {a.Body}")];
        }

        var expected = await TalkAsync(known);
        Assert.Equal(["202", "202", "202", "202", "202", "429", "410", "410", "410", "410", "410", "429", "401", "401", "401", "401", "401", "429"], expected.Select(a => a[..3]));
        Assert.Equal(expected, await TalkAsync(unknown));
        Assert.Equal(expected, await TalkAsync(disabled));
        Assert.Equal(expected, await TalkAsync(invited));

        await SendAsync();
        Assert.Equal(5, Mails(known).Count);
        Assert.All([unknown, disabled, invited], login => Assert.Empty(Mails(login)));
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_sign_in_for_fifteen_minutes_also_after_a_restart()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        for (var i = 0; i < 5; i++)
        {
            // Slow tries: the wait is counted from the last one, not from the first.
            database.Clock.Add(TimeSpan.FromMinutes(2));
            Assert.Equal((401, "sign_in_failed"), (await SignInAsync(api, person, "wrong wrong")).Result);
        }

        Assert.Equal((429, "too_many_tries"), (await SignInAsync(api, person, OldPassword)).Result);
        var restarted = await database.StartApiAsync();
        Assert.Equal((429, "too_many_tries"), (await SignInAsync(restarted, person, OldPassword)).Result);
        database.Clock.Add(TimeSpan.FromMinutes(14));
        Assert.Equal(429, (await SignInAsync(api, person, OldPassword)).Result.Status);
        database.Clock.Add(TimeSpan.FromMinutes(1));
        Assert.Equal(200, (await SignInAsync(api, person, OldPassword)).Result.Status);
        await using var admin = await database.AsAdminAsync("platform");
        Assert.Equal(1, await admin.AskAsync($"select count(*) from aud.AuditEntry a join plat.[User] u on u.Id = a.RecordId where u.Email = '{person}' and a.Action = 'sign_in_locked'"));
    }

    [Fact]
    public async Task The_email_and_the_phone_of_a_person_have_one_count()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var phone = $"2010{Random.Shared.Next(10_000_000, 99_999_999)}";
        await ChangeAsync(person, u => u.Phone = phone);
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(401, (await SignInAsync(api, i % 2 == 0 ? person : phone, "wrong wrong")).Result.Status);
        }

        Assert.Equal(429, (await SignInAsync(api, phone, OldPassword)).Result.Status);
        Assert.Equal(429, (await SignInAsync(api, person, OldPassword)).Result.Status);
    }

    [Fact]
    public async Task A_new_password_opens_a_locked_sign_in()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        for (var i = 0; i < 5; i++)
        {
            await SignInAsync(api, person, "wrong wrong");
        }

        Assert.Equal(429, (await SignInAsync(api, person, OldPassword)).Result.Status);
        var browser = api.NewBrowser();
        Assert.Equal(204, (await ResetAsync(browser, person, await AskAsync(browser, person))).Status);
        Assert.Equal(200, (await SignInAsync(api, person, NewPassword)).Result.Status);
    }

    [Fact]
    public async Task Five_wrong_tries_end_a_code_also_after_a_restart()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var browser = api.NewBrowser();
        var code = await AskAsync(browser, person);
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(NotRight, Result(await ResetAsync(browser, person, code == "000000" ? "111111" : "000000")));
        }

        var restarted = (await database.StartApiAsync()).NewBrowser();
        Assert.Equal(NotRight, Result(await ResetAsync(restarted, person, code)));
    }

    [Fact]
    public async Task A_short_password_costs_nothing_and_arabic_digits_work()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var browser = api.NewBrowser();
        var code = await AskAsync(browser, person);
        for (var i = 0; i < 7; i++)
        {
            Assert.Equal((422, "not_valid"), Result(await ResetAsync(browser, person, code, "short")));
        }

        Assert.Equal(422, (await browser.PostAsync("/api/auth/reset-password", new { login = person, password = NewPassword })).Status);
        Assert.Equal(422, (await browser.PostAsync("/api/auth/forgot-password", new { })).Status);
        var arabic = string.Concat(code.Select(c => (char)(c - '0' + '٠')));
        Assert.Equal(204, (await ResetAsync(browser, person, arabic)).Status);
    }

    [Fact]
    public async Task The_second_factor_is_still_asked()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api, TestDatabase.PlatformCompany);
        var signedIn = await SignInAsync(api, person, OldPassword);
        var secret = (await signedIn.Browser.PostAsync("/api/auth/second-factor/setup")).Body.GetProperty("secret").GetString()!;
        Assert.Equal(200, (await signedIn.Browser.PostAsync("/api/auth/second-factor", new { code = OneTimeCode.At(OneTimeCode.Bytes(secret), database.Clock.UtcNow) })).Status);

        var browser = api.NewBrowser();
        Assert.Equal(204, (await ResetAsync(browser, person, await AskAsync(browser, person))).Status);
        var answer = await browser.PostAsync("/api/auth/sign-in", new { login = person, password = NewPassword });
        Assert.Equal("second_factor", answer.Body.GetProperty("next").GetString());
        Assert.Equal(401, (await browser.GetAsync("/api/me/companies")).Status);
    }

    [Fact]
    public async Task Calls_at_the_same_moment_give_one_code_and_one_new_password()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var asked = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => api.NewBrowser().PostAsync("/api/auth/forgot-password", new { login = person })));
        Assert.All(asked, a => Assert.Equal(202, a.Status));

        var code = await AskAsync(api.NewBrowser(), person);
        var used = await Task.WhenAll(Enumerable.Range(0, 4).Select(i => ResetAsync(api.NewBrowser(), person, code, $"new password {i}")));
        Assert.Equal([204, 410, 410, 410], used.Select(a => a.Status).Order());
    }

    [Fact]
    public async Task Neither_the_log_nor_the_tables_show_the_code()
    {
        var api = await database.StartApiAsync();
        var person = await NewPersonAsync(api);
        var code = await AskAsync(api.NewBrowser(), person);
        await using var admin = await database.AsAdminAsync("platform");
        var saved = (string)(await admin.AskAsync($"select c.CodeHash from plat.SignInCode c join plat.[User] u on u.Id = c.UserId where u.Email = '{person}'"))!;
        Assert.DoesNotContain(code, saved, StringComparison.Ordinal);
        Assert.NotEqual(Keys.Hash(code), saved);
        Assert.Equal(0, await admin.AskAsync($"select count(*) from aud.AuditEntry a join plat.[User] u on u.Id = a.RecordId where u.Email = '{person}' and (cast(a.Changes as nvarchar(max)) like '%\"{code}\"%' or a.RecordLabel like '%{code}%')"));
    }

    [Fact]
    public async Task An_invitation_needs_an_address_that_email_can_reach()
    {
        var refusal = await Assert.ThrowsAsync<DomainException>(() => InviteAsync("a@example.test, b@example.test", TestDatabase.Volt));
        Assert.Equal(ErrorCode.NotValid, refusal.Code);
    }

    private static string Address() => $"person-{Guid.NewGuid():N}@example.test";

    private static (int Status, string? Code) Result(Answer answer) => (answer.Status, answer.Code);

    private static Task<Answer> ResetAsync(Browser browser, string login, string code, string password = NewPassword) =>
        browser.PostAsync("/api/auth/reset-password", new { login, code, password });

    private static async Task<((int Status, string? Code) Result, Browser Browser)> SignInAsync(TestApi api, string login, string password)
    {
        var browser = api.NewBrowser();
        return (Result(await browser.PostAsync("/api/auth/sign-in", new { login, password })), browser);
    }

    /// <summary>Asks for a code and reads it from the newest email.</summary>
    private async Task<string> AskAsync(Browser browser, string login)
    {
        var before = Mails(login).Select(m => m.MessageId).ToHashSet();
        Assert.Equal(202, (await browser.PostAsync("/api/auth/forgot-password", new { login })).Status);
        await SendAsync();
        var mail = Mails(login).Where(m => !before.Contains(m.MessageId)).MaxBy(m => long.Parse(m.MessageId!.Split('@')[0], System.Globalization.CultureInfo.InvariantCulture))!;
        return Code().Match(mail.TextBody!).Value;
    }

    private Task<int> SendAsync() => database.Services.GetRequiredService<EmailDispatcher>().SendWaitingAsync();

    private List<MimeMessage> Mails(string to) => Directory.Exists(database.MailFolder)
        ? [.. Directory.GetFiles(database.MailFolder).Select(f => MimeMessage.Load(f)).Where(m => m.To.Mailboxes.Any(t => t.Address == to))]
        : [];

    private async Task<string> InviteAsync(string email, string company)
    {
        await using var scope = database.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<InvitationService>()
            .InviteAsync(new NewPerson("شخص جديد", email, null), await database.TenantIdAsync(company), null, TimeSpan.FromHours(1));
    }

    /// <summary>Each test has its own person, so no lock and no new password reaches another test.</summary>
    private async Task<string> NewPersonAsync(TestApi api, string company = TestDatabase.Volt)
    {
        var email = Address();
        var code = await InviteAsync(email, company);
        Assert.Equal(204, (await api.NewBrowser().PostAsync($"/api/invitations/{code}/accept", new { password = OldPassword })).Status);
        return email;
    }

    private async Task ChangeAsync(string email, Action<User> change)
    {
        await using var scope = database.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PeopleContext>();
        change(await db.Users.SingleAsync(u => u.Email == email));
        await db.SaveChangesAsync();
    }

    [GeneratedRegex(@"\b\d{6}\b")]
    private static partial Regex Code();
}
