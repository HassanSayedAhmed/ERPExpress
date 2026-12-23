using System.Text.Json.Serialization;
using Erp.Access.Data.Platform;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Erp.Tenancy.Contracts;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Erp.Access.SignIn;

[JsonConverter(typeof(JsonStringEnumConverter<SignInNext>))]
public enum SignInNext
{
    [JsonStringEnumMemberName("done")] Done,
    [JsonStringEnumMemberName("second_factor")] SecondFactor,

    /// <summary>The person needs a second factor and has none yet.</summary>
    [JsonStringEnumMemberName("set_second_factor")] SetSecondFactor,
}

public sealed record SignedIn(SignInNext Next, string Key);

/// <summary>For the authenticator app: a text to type, or a link to show as a QR picture.</summary>
public sealed record SecondFactorSetup(string Secret, string Uri);

public sealed class SignInService(
    PeopleContext db, SessionStore sessions, TryLimiter tries, IPasswordHasher<User> passwords, IDataProtectionProvider protection,
    ICompanyDirectory companies, IAccessGrants grants, IAuditLog audit, CallContext call, IClock clock, IOptions<SignInSettings> settings)
{
    /// <summary>Checked when there is no such person, so that the answer takes the same time.</summary>
    private static readonly string NobodyHash = new PasswordHasher<User>().HashPassword(null!, Keys.New());

    private readonly IDataProtector _protector = protection.CreateProtector("Erp.Access.SecondFactor");

    /// <param name="companyCode">Given by the agent app. That session works in this company only.</param>
    public async Task<SignedIn> SignInAsync(string login, string password, string? companyCode, CancellationToken ct)
    {
        var name = LoginName.Clean(login, settings.Value.HomeCountryCode);
        tries.Take($"login:{name}");
        var user = name.Length == 0 ? null : await db.Users.SingleOrDefaultAsync(u => u.Email == name || u.Phone == name, ct);
        var check = passwords.VerifyHashedPassword(user!, user?.PasswordHash ?? NobodyHash, password);
        var member = companyCode is null ? null : await MemberCompanyAsync(user?.Id, companyCode, ct);
        if (user is not { State: UserState.Active, PasswordHash: not null } || check == PasswordVerificationResult.Failed || (companyCode is not null && member is null))
        {
            await audit.LogAsync(AuditStore.Platform, "sign_in_failed", "user", user?.Id, ct: ct);
            throw new DomainException(ErrorCode.SignInFailed);
        }

        tries.Clear($"login:{name}");
        if (check == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwords.HashPassword(user, password);
        }

        var needsMore = user.SecondFactorOn || await MustHaveSecondFactorAsync(user.Id, ct);
        var key = "";
        await db.Session.InTransactionAsync(
            async inner =>
            {
                key = sessions.Open(user.Id, companyCode is null ? SessionKind.Web : SessionKind.App, member, needsMore);
                await db.SaveChangesAsync(inner);
                await audit.LogAsync(AuditStore.Platform, needsMore ? "sign_in_first_step" : "sign_in", "user", user.Id, ct: inner);
            },
            ct);
        return new SignedIn(!needsMore ? SignInNext.Done : user.SecondFactorOn ? SignInNext.SecondFactor : SignInNext.SetSecondFactor, key);
    }

    /// <summary>Gives a new secret. It counts only after <see cref="SecondFactorAsync"/> gets a right code from it.</summary>
    public async Task<SecondFactorSetup> SetUpSecondFactorAsync(CancellationToken ct)
    {
        var user = await db.Users.SingleAsync(u => u.Id == call.SignedIn.UserId, ct);
        if (user.SecondFactorOn)
        {
            // Else a person who has only the password could replace the second factor.
            throw new DomainException(ErrorCode.NotAllowed);
        }

        var secret = OneTimeCode.NewSecret();
        user.SecondFactorSecret = _protector.Protect(Convert.ToBase64String(secret));
        await db.SaveChangesAsync(ct);
        var text = OneTimeCode.Text(secret);
        var issuer = Uri.EscapeDataString(settings.Value.Issuer);
        var account = Uri.EscapeDataString(user.Email ?? user.Phone ?? user.Id.ToString());
        return new SecondFactorSetup(text, $"otpauth://totp/{issuer}:{account}?secret={text}&issuer={issuer}");
    }

    /// <summary>Checks the code, and gives the new key of the session.</summary>
    public async Task<SignedIn> SecondFactorAsync(string code, CancellationToken ct)
    {
        var person = call.SignedIn;
        var who = $"code:{person.UserId}";
        tries.Take(who);
        var user = await db.Users.SingleAsync(u => u.Id == person.UserId, ct);
        var step = user.SecondFactorSecret is null
            ? null
            : OneTimeCode.Find(Convert.FromBase64String(_protector.Unprotect(user.SecondFactorSecret)), code, clock.UtcNow, user.SecondFactorLastStep);
        if (step is null)
        {
            await audit.LogAsync(AuditStore.Platform, "second_factor_failed", "user", user.Id, ct: ct);
            throw new DomainException(ErrorCode.SignInFailed);
        }

        tries.Clear(who);
        var key = "";
        await db.Session.InTransactionAsync(
            async inner =>
            {
                // The row version of the person makes one code work once, also for two calls at the same moment.
                user.SecondFactorLastStep = step.Value;
                user.SecondFactorOn = true;
                key = sessions.PassSecondFactor(await db.Sessions.SingleAsync(s => s.Id == person.SessionId, inner));
                await db.SaveChangesAsync(inner);
                await audit.LogAsync(AuditStore.Platform, "sign_in", "user", user.Id, ct: inner);
            },
            ct);
        return new SignedIn(SignInNext.Done, key);
    }

    public async Task SignOutAsync(CancellationToken ct)
    {
        var person = call.SignedIn;
        await db.Session.InTransactionAsync(
            async inner =>
            {
                await sessions.EndAsync(person.SessionId, "sign_out", inner);
                await audit.LogAsync(AuditStore.Platform, "sign_out", "user", person.UserId, ct: inner);
            },
            ct);
    }

    /// <summary>Platform admins and implementers must have one (T-10).</summary>
    private async Task<bool> MustHaveSecondFactorAsync(RecordId userId, CancellationToken ct)
    {
        var platform = await companies.FindPlatformAsync(ct);
        return (platform is not null && await db.Memberships.AnyAsync(m => m.UserId == userId && m.TenantId == platform.Place.TenantId && m.State == MembershipState.Active, ct))
            || await grants.IsImplementerAsync(userId, ct)
            || (await grants.ValidAsync(userId, ct)).Count > 0;
    }

    private async Task<int?> MemberCompanyAsync(RecordId? userId, string code, CancellationToken ct)
    {
        var company = await companies.FindAsync(code.Trim(), ct);
        return company is not null && await db.Memberships.AnyAsync(m => m.UserId == userId && m.TenantId == company.Place.TenantId && m.State == MembershipState.Active, ct)
            ? company.Place.TenantId
            : null;
    }
}
