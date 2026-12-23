using Erp.Kernel.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Erp.Platform.Context;

/// <summary>The one route that a person may call between the password and the second factor.</summary>
public sealed class PendingSessionAllowed;

/// <summary>
/// Answers "who and where" before any endpoint runs. It is closed by default: a route under /api needs a session,
/// /api/app also needs a company the person may enter, and /api/admin needs a member of the platform's own company.
/// Only a route marked AllowAnonymous is open.
/// </summary>
public sealed class CallContextMiddleware(RequestDelegate next)
{
    public const string CompanyHeader = "X-Tenant";
    public const string SessionCookie = "sid";

    private const string Bearer = "Bearer ";

    public async Task InvokeAsync(HttpContext http, CallContext call, ISessionReader sessions, ICompanyDoor door)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(call);
        ArgumentNullException.ThrowIfNull(sessions);
        ArgumentNullException.ThrowIfNull(door);
        call.Ip = http.Connection.RemoteIpAddress?.ToString();
        call.RequestId = http.TraceIdentifier;
        var path = http.Request.Path;
        if (!path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
        {
            await next(http);
            return;
        }

        var ct = http.RequestAborted;
        var marks = http.GetEndpoint()?.Metadata;
        var isOpen = marks?.GetMetadata<IAllowAnonymous>() is not null;
        var (key, fromCookie) = SessionKey(http.Request);
        if (fromCookie)
        {
            RefuseOtherSites(http.Request);
        }

        var session = key is null ? null : await sessions.FindAsync(key, ct);
        if (session is null)
        {
            if (!isOpen)
            {
                throw new DomainException(ErrorCode.NotSignedIn);
            }

            await next(http);
            return;
        }

        if (session.WaitsForSecondFactor && !isOpen && marks?.GetMetadata<PendingSessionAllowed>() is null)
        {
            throw new DomainException(ErrorCode.SecondFactorNeeded);
        }

        call.SetPerson(new CallPerson(session.UserId, session.SessionId));
        if (path.StartsWithSegments("/api/admin", StringComparison.OrdinalIgnoreCase))
        {
            Enter(call, session, await door.FindPlatformAsync(session.UserId, ct) ?? throw new DomainException(ErrorCode.NotAllowed));
        }
        else if (http.Request.Headers.TryGetValue(CompanyHeader, out var code) && code is [{ Length: > 0 } company])
        {
            // The same answer for "not yours" and "not there", so nobody can learn which companies exist.
            Enter(call, session, await door.FindAsync(session.UserId, company, ct) ?? throw new DomainException(ErrorCode.NotFound));
        }
        else if (path.StartsWithSegments("/api/app", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainException(ErrorCode.CompanyNeeded);
        }

        await next(http);
    }

    private static void Enter(CallContext call, SessionFound session, WayIn way)
    {
        if (session.TenantId is { } only && only != way.Company.TenantId)
        {
            throw new DomainException(ErrorCode.NotFound);
        }

        // Checked here as well as at sign-in: a person can become an implementer while a session is open.
        if ((way.Company.IsPlatform || way.Kind != ActorKind.User) && !session.HasSecondFactor)
        {
            throw new DomainException(ErrorCode.SecondFactorNeeded);
        }

        call.Enter(way.Company, way.Kind, way.GrantId, way.ReadOnly);
    }

    private static (string? Key, bool FromCookie) SessionKey(HttpRequest request)
    {
        var header = request.Headers.Authorization.ToString();
        if (header.StartsWith(Bearer, StringComparison.OrdinalIgnoreCase))
        {
            return (header[Bearer.Length..].Trim(), false);
        }

        return request.Cookies.TryGetValue(SessionCookie, out var cookie) && cookie.Length > 0 ? (cookie, true) : (null, false);
    }

    /// <summary>The cookie is SameSite=Strict. This is a second check for a change that another site starts.</summary>
    private static void RefuseOtherSites(HttpRequest request)
    {
        if (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method))
        {
            return;
        }

        var site = request.Headers["Sec-Fetch-Site"].ToString();
        if (site is not ("" or "same-origin" or "none"))
        {
            throw new DomainException(ErrorCode.NotAllowed);
        }
    }
}

public static class CallContextRegistration
{
    /// <summary>After routing, so that it can read the marks of the endpoint.</summary>
    public static IApplicationBuilder UseCallContext(this IApplicationBuilder app) => app.UseMiddleware<CallContextMiddleware>();
}
