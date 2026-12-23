using Erp.Kernel.Ids;

namespace Erp.Platform.Context;

/// <summary>
/// A session as the server keeps it (T-10). <paramref name="WaitsForSecondFactor"/>: the person gave only the password so far.
/// <paramref name="TenantId"/>: a session of the agent app works in one company only.
/// </summary>
public sealed record SessionFound(RecordId SessionId, RecordId UserId, bool WaitsForSecondFactor, bool HasSecondFactor, int? TenantId);

/// <summary>Finds a live session from the key in the cookie or in the bearer header. The Access module supplies it.</summary>
public interface ISessionReader
{
    Task<SessionFound?> FindAsync(string key, CancellationToken ct);
}

/// <summary>How a person comes into a company, checked on every call.</summary>
public sealed record WayIn(CompanyPlace Company, ActorKind Kind, RecordId? GrantId, bool ReadOnly);

/// <summary>Says if a person may enter a company now, by membership or by a grant that is valid (T-11). The Access module supplies it.</summary>
public interface ICompanyDoor
{
    Task<WayIn?> FindAsync(RecordId userId, string companyCode, CancellationToken ct);

    /// <summary>The platform's own company, for members only. A grant never opens it (T-12).</summary>
    Task<WayIn?> FindPlatformAsync(RecordId userId, CancellationToken ct);
}

/// <summary>Names for "changed by". Kept apart, because users are in the platform store.</summary>
public interface IPersonNames
{
    Task<string?> FindAsync(RecordId userId, CancellationToken ct);
}
