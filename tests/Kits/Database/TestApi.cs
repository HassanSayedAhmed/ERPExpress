using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text.Json;
using Erp.Access.SignIn;
using Erp.Migrator;
using Microsoft.AspNetCore.TestHost;

namespace Erp.TestKits;

public sealed record Answer(int Status, JsonElement Body, HttpResponseMessage Raw)
{
    public string? Code => Body.ValueKind == JsonValueKind.Object && Body.TryGetProperty("code", out var code) ? code.GetString() : null;
}

public sealed class TestApi(TestServer server, TestClock clock)
{
    /// <summary>The services of this process. The API has a memory of its own, apart from the one of the test.</summary>
    public IServiceProvider Services => server.Services;

    /// <summary>A browser that nobody signed in with.</summary>
    public Browser NewBrowser() => new(new HttpClient(server.CreateHandler()) { BaseAddress = new Uri("https://localhost") });

    /// <summary>Opens a live connection as a page of the browser does: the cookie, the site of the page, and the company in the address.</summary>
    public async Task<WebSocket> ConnectAsync(Browser browser, string path, string? origin = "https://localhost")
    {
        ArgumentNullException.ThrowIfNull(browser);
        var client = server.CreateWebSocketClient();
        client.ConfigureRequest = request =>
        {
            request.Headers.Cookie = $"sid={browser.Cookie}";
            if (origin is not null)
            {
                request.Headers.Origin = origin;
            }
        };
        return await client.ConnectAsync(new Uri($"wss://localhost{path}"), CancellationToken.None);
    }

    /// <summary>Signs in like a person: the password, and then the code of the authenticator app.</summary>
    public async Task<Browser> SignInAsync(TestUser user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var browser = NewBrowser();
        var first = await browser.PostAsync("/api/auth/sign-in", new { login = user.Login, password = user.Password });
        if (first.Status == 200 && user.SecondFactor is not null)
        {
            // A code works once, so each sign-in of this person needs the next one.
            clock.Add(TimeSpan.FromSeconds(30));
            first = await browser.PostAsync("/api/auth/second-factor", new { code = OneTimeCode.At(OneTimeCode.Bytes(user.SecondFactor), clock.UtcNow) });
        }

        return first.Status == 200 ? browser : throw new InvalidOperationException($"Sign-in failed: {first.Body}");
    }
}

/// <summary>Keeps the cookie, as a browser does.</summary>
public sealed class Browser(HttpClient http)
{
    public string? Cookie { get; set; }

    public string? Company { get; set; }

    public Task<Answer> GetAsync(string path) => SendAsync(new HttpRequestMessage(HttpMethod.Get, path));

    public Task<Answer> PostAsync(string path, object? body = null) =>
        SendAsync(new HttpRequestMessage(HttpMethod.Post, path) { Content = body is null ? null : JsonContent.Create(body) });

    public async Task<Answer> SendAsync(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (Cookie is not null)
        {
            request.Headers.Add("Cookie", $"sid={Cookie}");
        }

        if (Company is not null && !request.Headers.Contains("X-Tenant"))
        {
            request.Headers.Add("X-Tenant", Company);
        }

        var response = await http.SendAsync(request);
        if (response.Headers.TryGetValues("Set-Cookie", out var cookies) && cookies.LastOrDefault(c => c.StartsWith("sid=", StringComparison.Ordinal)) is { } set)
        {
            Cookie = set[4..].Split(';')[0] is { Length: > 0 } key ? key : null;
        }

        var isJson = response.Content.Headers.ContentType?.MediaType?.EndsWith("json", StringComparison.Ordinal) ?? false;
        var text = isJson ? await response.Content.ReadAsStringAsync() : "";
        using var json = JsonDocument.Parse(text.Length == 0 ? "null" : text);
        return new Answer((int)response.StatusCode, json.RootElement.Clone(), response);
    }
}
