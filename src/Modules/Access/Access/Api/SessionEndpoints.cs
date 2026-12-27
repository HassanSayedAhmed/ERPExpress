using Erp.Access.Data.Platform;
using Erp.Access.SignIn;
using Erp.Kernel.Errors;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Erp.Tenancy.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Erp.Access.Api;

public sealed record SignInInput(string? Login, string? Password, string? CompanyCode);

/// <param name="Next">What the screen does now.</param>
/// <param name="Key">For the agent app only. A browser gets it in the cookie.</param>
public sealed record SignInAnswer(SignInNext Next, string? Key);

public sealed record CodeInput(string? Code);

public sealed record PasswordInput(string? Password);

public sealed record ForgotPasswordInput(string? Login);

public sealed record ResetPasswordInput(string? Login, string? Code, string? Password);

/// <param name="StatusReason">For the owner only.</param>
public sealed record CompanyAccess(string Code, Text2 Name, string Way, string Environment, DateTime? Until, string TimeZone, TenantStatus Status, string? StatusReason);

public static class SessionEndpoints
{
    public const string SignInLimit = "sign-in";

    public static void Map(IEndpointRouteBuilder routes)
    {
        var auth = routes.MapGroup("/api/auth").RequireRateLimiting(SignInLimit);
        auth.MapPost("/sign-in", SignInAsync).AllowAnonymous();
        auth.MapPost("/second-factor/setup", async (SignInService signIn, CancellationToken ct) => TypedResults.Ok(await signIn.SetUpSecondFactorAsync(ct)))
            .WithMetadata(new PendingSessionAllowed());
        auth.MapPost("/second-factor", SecondFactorAsync).WithMetadata(new PendingSessionAllowed());
        auth.MapPost("/sign-out", SignOutAsync).WithMetadata(new PendingSessionAllowed());
        auth.MapPost("/forgot-password", ForgotPasswordAsync).AllowAnonymous();
        auth.MapPost("/reset-password", ResetPasswordAsync).AllowAnonymous();
        routes.MapPost("/api/invitations/{code}/accept", AcceptAsync).AllowAnonymous().RequireRateLimiting(SignInLimit);
        routes.MapGet("/api/me/companies", CompaniesAsync);
    }

    private static async Task<IResult> SignInAsync(SignInInput input, SignInService signIn, HttpResponse response, CancellationToken ct)
    {
        var login = Needed(input.Login, "login");
        var done = await signIn.SignInAsync(login, Needed(input.Password, "password"), input.CompanyCode, ct);
        if (input.CompanyCode is not null)
        {
            return TypedResults.Ok(new SignInAnswer(done.Next, done.Key));
        }

        SetCookie(response, done.Key);
        return TypedResults.Ok(new SignInAnswer(done.Next, null));
    }

    private static async Task<IResult> SecondFactorAsync(CodeInput input, SignInService signIn, HttpContext http, CancellationToken ct)
    {
        var done = await signIn.SecondFactorAsync(Needed(input.Code, "code"), ct);
        if (http.Request.Headers.Authorization.Count > 0)
        {
            return TypedResults.Ok(new SignInAnswer(done.Next, done.Key));
        }

        SetCookie(http.Response, done.Key);
        return TypedResults.Ok(new SignInAnswer(done.Next, null));
    }

    private static async Task<IResult> SignOutAsync(SignInService signIn, HttpResponse response, CancellationToken ct)
    {
        await signIn.SignOutAsync(ct);
        response.Cookies.Delete(CallContextMiddleware.SessionCookie, Cookie());
        return TypedResults.NoContent();
    }

    /// <summary>The same answer whether the account exists or not.</summary>
    private static async Task<IResult> ForgotPasswordAsync(ForgotPasswordInput input, ForgotPassword forgot, CancellationToken ct)
    {
        await forgot.SendCodeAsync(Needed(input.Login, "login"), ct);
        return TypedResults.StatusCode(StatusCodes.Status202Accepted);
    }

    private static async Task<IResult> ResetPasswordAsync(ResetPasswordInput input, ForgotPassword forgot, CancellationToken ct)
    {
        await forgot.ResetAsync(Needed(input.Login, "login"), Needed(input.Code, "code"), Needed(input.Password, "password"), ct);
        return TypedResults.NoContent();
    }

    private static async Task<IResult> AcceptAsync(string code, PasswordInput input, InvitationService invitations, TryLimiter tries, CancellationToken ct)
    {
        tries.Take($"invitation:{Keys.Hash(code)}");
        await invitations.AcceptAsync(code, Needed(input.Password, "password"), ct);
        return TypedResults.NoContent();
    }

    private static async Task<IResult> CompaniesAsync(PeopleContext db, ICompanyDirectory companies, IAccessGrants grants, CallContext call, CancellationToken ct)
    {
        var userId = call.SignedIn.UserId;
        var own = await db.Memberships.Where(m => m.UserId == userId && m.State == MembershipState.Active).Select(m => m.TenantId).ToListAsync(ct);
        var ways = (await grants.ValidAsync(userId, ct)).Where(g => !own.Contains(g.TenantId)).DistinctBy(g => g.TenantId).ToDictionary(g => g.TenantId);
        var found = await companies.FindManyAsync([.. own, .. ways.Keys], ct);
        return TypedResults.Ok(found.Select(c =>
        {
            var grant = ways.GetValueOrDefault(c.Place.TenantId);
            var way = grant is null ? "member" : grant.Kind == GrantKind.Support ? "support" : "implementer";
            var reason = c.OwnerUserId == userId ? c.StatusReason : null;
            return new CompanyAccess(c.Place.Code, c.Name, way, c.Place.IsSandbox ? "sandbox" : "production", grant?.EndsAt, c.TimeZone, c.Status, reason);
        }));
    }

    private static string Needed(string? value, string field) => string.IsNullOrWhiteSpace(value)
        ? throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { [field] = "needed" })
        : value;

    private static void SetCookie(HttpResponse response, string key) => response.Cookies.Append(CallContextMiddleware.SessionCookie, key, Cookie());

    /// <summary>No script can read it, it goes only over HTTPS, and another site cannot send it. The server decides when it ends.</summary>
    private static CookieOptions Cookie() => new() { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Strict, Path = "/", IsEssential = true };
}
