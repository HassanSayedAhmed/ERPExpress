using System.Collections.Frozen;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Erp.Configuration.Access;

/// <summary>Which feature a route belongs to, from the «routes» of every settings.json. No endpoint has to remember to ask.</summary>
public sealed partial class FeatureRoutes(IEnumerable<ManifestSource> sources)
{
    private readonly FrozenDictionary<string, string> _features = sources.SelectMany(s => s.Manifest.Routes)
        .Where(r => r.Feature is not null).ToFrozenDictionary(r => Name(r.Method, r.Path), r => r.Feature!, StringComparer.OrdinalIgnoreCase);

    public string? Find(Endpoint? endpoint, string method) =>
        endpoint is RouteEndpoint { RoutePattern.RawText: { } path } ? _features.GetValueOrDefault(Name(HttpMethods.IsHead(method) ? HttpMethods.Get : method, path)) : null;

    /// <summary>The name and the type of a parameter are for the code, and do not make another route.</summary>
    public static string Name(string method, string path) => $"{method} /{Parameter().Replace(path, "{}").Trim('/')}";

    [GeneratedRegex(@"\{[^}]*\}")]
    private static partial Regex Parameter();
}

/// <summary>
/// The time at which a person opened a screen, signed by the server for this person and this company. The browser gives it back
/// with a save. So work that was open when a service closed is not lost (ST-140).
/// </summary>
public sealed class FormTimes(IDataProtectionProvider protection, IClock clock)
{
    public const string Header = "X-Form-Opened";

    private readonly IDataProtector _protector = protection.CreateProtector("Erp.Configuration.FormOpened");

    public string Make(CallContext call) => _protector.Protect($"{Who(call)}|{clock.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture)}");

    /// <summary>Null when it is not from this server, or is of another person or company. The call then goes on without it.</summary>
    public DateTime? Read(string text, CallContext call)
    {
        try
        {
            var parts = _protector.Unprotect(text).Split('|');
            return parts[0] == Who(call) ? new DateTime(long.Parse(parts[1], CultureInfo.InvariantCulture), DateTimeKind.Utc) : null;
        }
        catch (CryptographicException)
        {
            return null;
        }
    }

    private static string Who(CallContext call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return string.Create(CultureInfo.InvariantCulture, $"{call.Company.TenantId}.{call.SignedIn.UserId.Value}");
    }
}

/// <summary>Asks the access check before the endpoint runs, for every route that belongs to a feature.</summary>
public sealed class FeatureGate(RequestDelegate next, FeatureRoutes routes, FormTimes times)
{
    public async Task InvokeAsync(HttpContext http, CallContext call, IFeatureAccess access, OpenForm form)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(form);
        if (routes.Find(http.GetEndpoint(), http.Request.Method) is not { } feature)
        {
            await next(http);
            return;
        }

        var toWrite = !(HttpMethods.IsGet(http.Request.Method) || HttpMethods.IsHead(http.Request.Method));
        if (toWrite && http.Request.Headers[FormTimes.Header] is [{ Length: > 0 } text])
        {
            form.OpenedAt = times.Read(text, call);
        }

        await access.NeedAsync(feature, toWrite, http.RequestAborted);
        if (!toWrite)
        {
            var opened = times.Make(call);
            http.Response.OnStarting(() =>
            {
                if (http.Response.StatusCode < StatusCodes.Status300MultipleChoices)
                {
                    http.Response.Headers[FormTimes.Header] = opened;
                }

                return Task.CompletedTask;
            });
        }

        await next(http);
    }
}

public static class FeatureGateRegistration
{
    /// <summary>After the call context, because the answer is about its company and its person.</summary>
    public static IApplicationBuilder UseFeatureAccess(this IApplicationBuilder app) => app.UseMiddleware<FeatureGate>();
}
