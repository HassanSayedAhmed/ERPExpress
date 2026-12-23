using Erp.Kernel.Errors;
using Erp.Kernel.Ids;

namespace Erp.Platform.Context;

public enum ActorKind
{
    System,
    User,
    Implementer,
    Support,
}

/// <summary>Where a call runs: one company, and the database that holds it.</summary>
public sealed record CompanyPlace(int TenantId, string Code, string StoreName, bool IsSandbox, bool IsPlatform);

/// <summary>Who makes the call. <paramref name="GrantId"/> is set when the way in is a time-limited grant (T-11).</summary>
public sealed record CallPerson(RecordId UserId, RecordId SessionId);

/// <summary>
/// "Who and where" for one call or one job (module-services §1). Empty at the start.
/// The company can be set once: a scope never moves from one company to another.
/// </summary>
public sealed class CallContext
{
    private CompanyPlace? _company;

    public CallPerson? Person { get; private set; }

    public ActorKind ActorKind { get; private set; } = ActorKind.System;

    public RecordId? GrantId { get; private set; }

    /// <summary>A grant can be read only. Then nothing is saved.</summary>
    public bool ReadOnly { get; private set; }

    public string? Ip { get; set; }

    public string RequestId { get; set; } = Guid.CreateVersion7().ToString("N");

    /// <summary>The reason a person typed for this action, if it needs one. It is checked before it is kept.</summary>
    public string? Reason { get; set; }

    public CompanyPlace? CompanyOrNull => _company;

    public CompanyPlace Company => _company ?? throw new DomainException(ErrorCode.CompanyNeeded);

    public CallPerson SignedIn => Person ?? throw new DomainException(ErrorCode.NotSignedIn);

    public void SetPerson(CallPerson person)
    {
        Person = person;
        ActorKind = ActorKind.User;
    }

    public void Enter(CompanyPlace company, ActorKind kind = ActorKind.System, RecordId? grantId = null, bool readOnly = false)
    {
        ArgumentNullException.ThrowIfNull(company);
        if (_company is not null && _company != company)
        {
            throw new InvalidOperationException("One scope belongs to one company. Open a new scope.");
        }

        _company = company;
        ActorKind = kind;
        GrantId = grantId;
        ReadOnly = readOnly;
    }
}
