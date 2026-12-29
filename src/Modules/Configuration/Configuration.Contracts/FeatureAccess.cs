namespace Erp.Configuration.Contracts;

/// <summary>What a person gets from a feature (settings-resolution §4).</summary>
public enum FeatureState
{
    Open,
    ReadOnly,

    /// <summary>It shows with a lock and «اطلبها». Its data does not.</summary>
    ShownLocked,

    Hidden,
}

/// <summary>The line of the table in settings-resolution §4 that decided.</summary>
public enum AccessReason
{
    None,
    FeatureOff,
    AccountClosed,
    ServiceUnpaid,
    RoleRefuses,
    RoleViewsOnly,
}

public sealed record AccessAnswer(FeatureState State, AccessReason Reason)
{
    public static readonly AccessAnswer Open = new(FeatureState.Open, AccessReason.None);

    public bool CanRead => State is FeatureState.Open or FeatureState.ReadOnly;

    public bool CanWrite => State is FeatureState.Open;

    /// <summary>Where the data can be read, it can be exported, also from a closed account (002 FR-003).</summary>
    public bool CanExport => CanRead;
}

/// <summary>
/// The one answer to "open, read only, locked or hidden" (C-10). Menus, search, reports, notifications and the API all ask it.
/// It is about the company and the person of the call.
/// </summary>
public interface IFeatureAccess
{
    ValueTask<AccessAnswer> FindAsync(string feature, CancellationToken ct = default);

    /// <summary>Refuses with the code of the API: feature_unavailable, feature_locked or feature_read_only.</summary>
    ValueTask NeedAsync(string feature, bool toWrite, CancellationToken ct = default);
}

public enum RoleReach
{
    Full,
    ViewOnly,
    Nothing,
}

/// <summary>
/// Lines 5 and 6 of the access check: what the role of the person allows in a feature. A role can only narrow (FR-024).
/// The Access module supplies it when roles are applied (002 T078).
/// </summary>
public interface IRoleReach
{
    ValueTask<RoleReach> FindAsync(string feature, CancellationToken ct = default);
}

/// <summary>Line 4: a service that is «موقوفة لعدم الرصيد». The Wallet module supplies it.</summary>
public interface IServicePayments
{
    ValueTask<bool> IsUnpaidAsync(string module, CancellationToken ct = default);
}
