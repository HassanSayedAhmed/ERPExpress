using Erp.Access.Data.Platform;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Erp.Access.SignIn;

public sealed record NewPerson(string Name, string? Email, string? Phone, string Language = "ar");

public sealed class InvitationService(
    PeopleContext db, SessionStore sessions, IClock clock, IRecordIdMaker ids, IPasswordHasher<User> passwords, IOptions<SignInSettings> settings)
{
    /// <summary>Invites a person to a company. A person who is already here keeps the same user. Gives the code for the link.</summary>
    public async Task<string> InviteAsync(NewPerson person, int tenantId, string? roleKey, TimeSpan validFor, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(person);
        var email = person.Email is null ? null : LoginName.Email(person.Email);
        var phone = person.Phone is null ? null : LoginName.Phone(person.Phone, settings.Value.HomeCountryCode);
        if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(phone))
        {
            throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { ["email"] = "needed" });
        }

        if (!string.IsNullOrEmpty(email) && !EmailSender.IsAddress(email))
        {
            // Refused here, because a code or an invitation could never reach it.
            throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { ["email"] = "not_valid" });
        }

        var user = await db.Users.FirstOrDefaultAsync(u => (email != null && u.Email == email) || (phone != null && u.Phone == phone), ct);
        if (user is null)
        {
            user = new User { Id = ids.Next(), Name = person.Name, Email = email, Phone = phone, Language = person.Language, State = UserState.Invited };
            db.Users.Add(user);
        }

        if (!await db.Memberships.AnyAsync(m => m.UserId == user.Id && m.TenantId == tenantId, ct))
        {
            db.Memberships.Add(new Membership { UserId = user.Id, TenantId = tenantId, State = MembershipState.Invited });
        }

        var code = Keys.New();
        db.Invitations.Add(new Invitation
        {
            Id = ids.Next(), TenantId = tenantId, UserId = user.Id, Email = email, Phone = phone, RoleKey = roleKey,
            CodeHash = Keys.Hash(code), ExpiresAt = clock.UtcNow + validFor,
        });
        await db.SaveChangesAsync(ct);
        return code;
    }

    /// <summary>
    /// Opens the company for the person. A new person sets the password here. A person who already has one must type it:
    /// a link that reaches the wrong hands must not change the password of an existing account.
    /// </summary>
    public async Task AcceptAsync(string code, string password, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(password);
        var (hash, now) = (Keys.Hash(code), clock.UtcNow);
        var invitation = await db.Invitations.SingleOrDefaultAsync(i => i.CodeHash == hash && i.UsedAt == null && i.ExpiresAt > now, ct)
            ?? throw new DomainException(ErrorCode.Expired);
        var user = await db.Users.SingleAsync(u => u.Id == invitation.UserId, ct);
        var membership = await db.Memberships.SingleAsync(m => m.UserId == user.Id && m.TenantId == invitation.TenantId, ct);
        if (user.State == UserState.Disabled || membership.State == MembershipState.Disabled)
        {
            throw new DomainException(ErrorCode.Expired);
        }

        if (user.PasswordHash is null)
        {
            Passwords.Check(password, settings.Value);
            user.PasswordHash = passwords.HashPassword(user, password);
            user.State = UserState.Active;
        }
        else if (passwords.VerifyHashedPassword(user, user.PasswordHash, password) == PasswordVerificationResult.Failed)
        {
            throw new DomainException(ErrorCode.SignInFailed);
        }

        membership.State = MembershipState.Active;
        invitation.UsedAt = now;
        await db.SaveChangesAsync(ct);
        await sessions.EndAllAsync(user.Id, "invitation_accepted", ct);
    }

    public Task<bool> HasActiveMemberAsync(int tenantId, CancellationToken ct = default) =>
        db.Memberships.AnyAsync(m => m.TenantId == tenantId && m.State == MembershipState.Active, ct);
}
