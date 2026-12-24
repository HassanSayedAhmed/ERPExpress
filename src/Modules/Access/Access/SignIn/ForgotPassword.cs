using System.Globalization;
using System.Security.Cryptography;
using Erp.Access.Contracts;
using Erp.Access.Data.Platform;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Erp.Platform.Auditing;
using Erp.Platform.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Erp.Access.SignIn;

/// <summary>
/// A new password with a code sent to the person (FR-008). It goes by email until the WhatsApp channel ships (T-24).
/// No answer here tells whether an account exists: the words are the same, and the slow part, the hash, is always done.
/// </summary>
public sealed class ForgotPassword(
    PeopleContext db, SessionStore sessions, TryLimiter tries, IPasswordHasher<User> passwords, IEmailSender emails,
    IAuditLog audit, IClock clock, IOptions<SignInSettings> settings)
{
    public async Task SendCodeAsync(string login, CancellationToken ct)
    {
        var name = LoginName.Clean(login, settings.Value.HomeCountryCode);
        tries.Take($"forgot:{name}");
        var code = RandomNumberGenerator.GetInt32(1_000_000).ToString("D6", CultureInfo.InvariantCulture);
        var hash = passwords.HashPassword(null!, code);
        if (await FindAsync(name, ct) is not { } id)
        {
            return;
        }

        await db.Session.InTransactionAsync(
            async inner =>
            {
                if (await LockAsync(id, inner) is not { State: UserState.Active, PasswordHash: not null, Email: { } email } user)
                {
                    // An invited person has the link of the invitation, and a person with only a phone waits for WhatsApp.
                    return;
                }

                var ends = clock.UtcNow + settings.Value.CodeTime;
                var saved = await db.SignInCodes.SingleOrDefaultAsync(c => c.UserId == id, inner);
                if (saved is null)
                {
                    db.SignInCodes.Add(new SignInCode { UserId = id, CodeHash = hash, Channel = CodeChannel.Email, ExpiresAt = ends });
                }
                else
                {
                    (saved.CodeHash, saved.Channel, saved.Tries, saved.ExpiresAt, saved.UsedAt) = (hash, CodeChannel.Email, 0, ends, null);
                }

                await db.SaveChangesAsync(inner);
                await emails.QueueAsync(Email(email, user.Language, code) with { UseBefore = ends }, inner);
                await audit.LogAsync(AuditStore.Platform, "password_code_sent", "user", id, ct: inner);
            },
            ct);
    }

    /// <summary>Sets the password, opens a locked sign-in, and ends every session. The next sign-in still asks for the second factor.</summary>
    public async Task ResetAsync(string login, string code, string password, CancellationToken ct)
    {
        // First, because it says nothing about the account and must not cost the person a try.
        Passwords.Check(password, settings.Value);
        var name = LoginName.Clean(login, settings.Value.HomeCountryCode);
        tries.Take($"reset:{name}");
        var digits = LoginName.Digits(code);
        var id = await FindAsync(name, ct);
        var done = false;
        if (id is null)
        {
            passwords.VerifyHashedPassword(null!, Passwords.NobodyHash, digits);
        }
        else
        {
            await db.Session.InTransactionAsync(async inner => done = await ResetAsync(id.Value, digits, password, inner), ct);
        }

        if (!done)
        {
            throw new DomainException(AccessErrors.CodeNotRight);
        }

        tries.Clear($"reset:{name}");
        tries.Clear($"forgot:{name}");
        tries.Clear(SignInService.TriesOf(id!.Value));
    }

    private async Task<bool> ResetAsync(RecordId id, string digits, string password, CancellationToken ct)
    {
        var user = await LockAsync(id, ct);
        var now = clock.UtcNow;
        var saved = await db.SignInCodes.SingleOrDefaultAsync(c => c.UserId == id, ct);
        var isOpen = user.State == UserState.Active && saved is { UsedAt: null } && saved.ExpiresAt > now && saved.Tries < settings.Value.MaxTries;
        var isRight = passwords.VerifyHashedPassword(user, isOpen ? saved!.CodeHash : Passwords.NobodyHash, digits) != PasswordVerificationResult.Failed;
        if (!isOpen || !isRight)
        {
            if (isOpen)
            {
                saved!.Tries++;
                await db.SaveChangesAsync(ct);
            }

            await audit.LogAsync(AuditStore.Platform, "password_reset_failed", "user", id, ct: ct);
            return false;
        }

        saved!.UsedAt = now;
        user.PasswordHash = passwords.HashPassword(user, password);
        user.LockedUntil = null;
        await db.SaveChangesAsync(ct);
        await sessions.EndAllAsync(id, "password_reset", ct);
        await audit.LogAsync(AuditStore.Platform, "password_reset", "user", id, ct: ct);
        return true;
    }

    private async Task<RecordId?> FindAsync(string name, CancellationToken ct) => name.Length == 0
        ? null
        : await db.Users.Where(u => u.Email == name || u.Phone == name).Select(u => (RecordId?)u.Id).SingleOrDefaultAsync(ct);

    /// <summary>Two calls for one person at the same moment go one after the other. So a code cannot work twice, and each wrong try is counted.</summary>
    private Task<User> LockAsync(RecordId id, CancellationToken ct) =>
        db.Users.FromSql($"select * from plat.[User] with (updlock, rowlock) where Id = {id.Value}").SingleAsync(ct);

    private NewEmail Email(string to, string language, string code)
    {
        var minutes = ((int)settings.Value.CodeTime.TotalMinutes).ToString(CultureInfo.InvariantCulture);
        return new NewEmail(
            "password_code", to, language,
            new Text2("كود كلمة السر الجديدة", "The code for your new password"),
            new Text2(
                $"الكود: {code}\nالكود صالح لمدة {minutes} دقايق، ولمرة واحدة بس.\nلو مش إنت اللي طلبته، متعملش حاجة، وكلمة السر هتفضل زي ما هي. متديش الكود لأي حد، حتى لو قال إنه من الدعم.",
                $"Code: {code}\nIt works for {minutes} minutes, and only once.\nIf you did not ask for it, do nothing, and your password stays the same. Never give this code to anyone, even a person who says they are from support."));
    }
}
