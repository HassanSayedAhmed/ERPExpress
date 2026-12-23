using Erp.Access.Contracts;
using Erp.Access.Data.Platform;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Erp.Access.SignIn;

/// <summary>Sessions on the server. Ending one works on the next call, because every call reads it (T-10).</summary>
public sealed class SessionStore(PeopleContext db, IClock clock, IRecordIdMaker ids, IOptions<SignInSettings> settings) : ISessionReader, ISessions
{
    /// <summary>"Last seen" is written at most this often, so a busy screen does not write on every call.</summary>
    private static readonly TimeSpan SeenEvery = TimeSpan.FromMinutes(5);

    public async Task<SessionFound?> FindAsync(string key, CancellationToken ct)
    {
        var (hash, now) = (Keys.Hash(key), clock.UtcNow);
        var found = await db.Sessions.AsNoTracking()
            .Where(s => s.KeyHash == hash && s.EndedAt == null && s.ExpiresAt > now)
            .Where(s => db.Users.Any(u => u.Id == s.UserId && u.State == UserState.Active))
            .SingleOrDefaultAsync(ct);
        if (found is null)
        {
            return null;
        }

        var waits = found.NeedsSecondFactor && found.SecondFactorAt is null;
        if (!waits && now - found.LastSeenAt >= SeenEvery)
        {
            var expires = Expires(found.Kind, found.CreatedAt, now);
            await db.Sessions.Where(s => s.Id == found.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastSeenAt, now).SetProperty(x => x.ExpiresAt, expires), ct);
        }

        return new SessionFound(found.Id, found.UserId, waits, found.SecondFactorAt is not null, found.TenantId);
    }

    /// <summary>Adds the session. The caller saves it. Gives the key, which is never seen again.</summary>
    public string Open(RecordId userId, SessionKind kind, int? tenantId, bool needsSecondFactor)
    {
        var (key, now) = (Keys.New(), clock.UtcNow);
        db.Sessions.Add(new Session
        {
            Id = ids.Next(),
            KeyHash = Keys.Hash(key),
            UserId = userId,
            Kind = kind,
            TenantId = tenantId,
            NeedsSecondFactor = needsSecondFactor,
            LastSeenAt = now,
            ExpiresAt = needsSecondFactor ? now + settings.Value.SecondFactorTime : Expires(kind, now, now),
        });
        return key;
    }

    /// <summary>The person proved the second factor. The key changes, so a key seen before this step is worth nothing.</summary>
    public string PassSecondFactor(Session session)
    {
        ArgumentNullException.ThrowIfNull(session);
        var (key, now) = (Keys.New(), clock.UtcNow);
        session.KeyHash = Keys.Hash(key);
        session.SecondFactorAt = now;
        session.LastSeenAt = now;
        session.ExpiresAt = Expires(session.Kind, now, now);
        return key;
    }

    public Task EndAsync(RecordId sessionId, string reason, CancellationToken ct = default) =>
        EndAsync(db.Sessions.Where(s => s.Id == sessionId), reason, ct);

    public Task EndAllAsync(RecordId userId, string reason, CancellationToken ct = default) =>
        EndAsync(db.Sessions.Where(s => s.UserId == userId), reason, ct);

    private Task<int> EndAsync(IQueryable<Session> which, string reason, CancellationToken ct)
    {
        var now = clock.UtcNow;
        return which.Where(s => s.EndedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.EndedAt, now).SetProperty(x => x.EndReason, reason), ct);
    }

    private DateTime Expires(SessionKind kind, DateTime opened, DateTime now)
    {
        if (kind == SessionKind.App)
        {
            return now + settings.Value.AppIdle;
        }

        var (idle, longest) = (now + settings.Value.WebIdle, opened + settings.Value.WebLongest);
        return idle < longest ? idle : longest;
    }
}
