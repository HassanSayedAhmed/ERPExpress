using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Erp.Api.Realtime;
using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using Erp.Platform.Data;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T223: the open screens of a company hear that its settings changed, and nobody else does (FR-056).</summary>
public sealed class PushTests(TestDatabase db)
{
    private Person Admin => new(db);

    [Fact]
    public async Task A_change_and_a_planned_start_reach_the_screens_of_the_company_and_no_other()
    {
        var api = await db.StartApiAsync();
        await using var volt = await OpenAsync(api, TestDatabase.Volt);
        await using var style = await OpenAsync(api, TestDatabase.StyleCorner);
        var first = await volt.NextAsync();
        await style.NextAsync();
        var company = await db.TenantIdAsync(TestDatabase.Volt);

        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(4), company);
        await CheckAsync(api);
        var second = await volt.NextAsync();
        Assert.NotEqual(first, second);
        Assert.Equal(second, (await api.Services.GetRequiredService<SettingsCache>().GetAsync(company)).Version);

        await Admin.SetAsync(SampleSettings.MaxAttempts, SettingLevel.Company, new Limit(6), company, from: db.Clock.UtcNow.AddHours(1));
        await CheckAsync(api);
        var planned = await volt.NextAsync();
        db.Clock.Add(TimeSpan.FromHours(2));
        await CheckAsync(api);
        var started = await volt.NextAsync();
        Assert.Equal(4, new HashSet<string> { first, second, planned, started }.Count);

        // Nothing came to the other company until a change of the platform, which reaches both. An earlier message would be read first here.
        await Admin.SetAsync(SampleSettings.MaxNotes, SettingLevel.Platform, new Limit(7));
        try
        {
            await CheckAsync(api);
            Assert.NotEqual(started, await volt.NextAsync());
            Assert.Equal((await api.Services.GetRequiredService<SettingsCache>().GetAsync(await db.TenantIdAsync(TestDatabase.StyleCorner))).Version, await style.NextAsync());
        }
        finally
        {
            await Admin.SetAsync(SampleSettings.MaxNotes, SettingLevel.Platform, new Limit(5));
        }
    }

    [Theory]
    [InlineData(TestDatabase.Volt, "https://evil.test", 403)]
    [InlineData(TestDatabase.Volt, "https://localhost.evil.test", 403)]
    [InlineData(TestDatabase.StyleCorner, "https://localhost", 404)]
    [InlineData("", "https://localhost", 400)]
    public async Task Another_site_another_company_and_no_company_get_no_connection(string company, string origin, int status)
    {
        var api = await db.StartApiAsync();
        var browser = await api.SignInAsync(db.User(TestDatabase.Volt));
        var refusal = await Assert.ThrowsAsync<InvalidOperationException>(() => api.ConnectAsync(browser, Path(company), origin));
        Assert.Contains($"{status}", refusal.Message, StringComparison.Ordinal);
        browser.Cookie = "nobody";
        refusal = await Assert.ThrowsAsync<InvalidOperationException>(() => api.ConnectAsync(browser, Path(TestDatabase.Volt)));
        Assert.Contains("401", refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_open_screen_keeps_no_database_connection()
    {
        var api = await db.StartApiAsync(change: s => s.PostConfigure<StoreSettings>(o => o.Platform += ";Max Pool Size=5;Connect Timeout=5"));
        var browser = await api.SignInAsync(db.User(TestDatabase.Volt));
        var screens = new List<Screen>();
        for (var i = 0; i < 12; i++)
        {
            screens.Add(new Screen(await api.ConnectAsync(browser, Path(TestDatabase.Volt))));
            await screens[i].NextAsync();
        }

        browser.Company = TestDatabase.Volt;
        Assert.Equal(200, (await browser.GetAsync("/api/app/config")).Status);
        Assert.Single(api.Services.GetRequiredService<OpenScreens>().Companies);
        foreach (var screen in screens)
        {
            await screen.DisposeAsync();
        }

        for (var i = 0; i < 100 && api.Services.GetRequiredService<OpenScreens>().Companies.Count > 0; i++)
        {
            await Task.Delay(50);
        }

        Assert.Empty(api.Services.GetRequiredService<OpenScreens>().Companies);
    }

    private static string Path(string company) => $"{ConfigHub.Path}?company={company}";

    private static Task<bool> CheckAsync(TestApi api) => api.Services.GetRequiredService<SettingsCache>().CheckAsync();

    private async Task<Screen> OpenAsync(TestApi api, string company)
    {
        var browser = await api.SignInAsync(db.User(company));
        return new Screen(await api.ConnectAsync(browser, Path(company)));
    }

    /// <summary>Speaks the JSON form of SignalR: each message ends with the character 30.</summary>
    private sealed class Screen(WebSocket socket) : IAsyncDisposable
    {
        private readonly StringBuilder _text = new();
        private bool _saidHello;

        public async Task<string> NextAsync()
        {
            using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            if (!_saidHello)
            {
                await socket.SendAsync(Encoding.UTF8.GetBytes("{\"protocol\":\"json\",\"version\":1}\u001e"), WebSocketMessageType.Text, true, limit.Token);
                _saidHello = true;
            }

            while (true)
            {
                var text = _text.ToString();
                if (text.IndexOf('\u001e', StringComparison.Ordinal) is var end and >= 0)
                {
                    _text.Remove(0, end + 1);
                    using var message = JsonDocument.Parse(text[..end]);
                    if (message.RootElement.TryGetProperty("target", out var target) && target.GetString() == ConfigHub.Message)
                    {
                        return message.RootElement.GetProperty("arguments")[0].GetString()!;
                    }

                    continue;
                }

                var buffer = new byte[4096];
                var part = await socket.ReceiveAsync(buffer, limit.Token);
                _text.Append(Encoding.UTF8.GetString(buffer, 0, part.Count));
            }
        }

        public async ValueTask DisposeAsync()
        {
            using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, null, limit.Token);
            socket.Dispose();
        }
    }
}
