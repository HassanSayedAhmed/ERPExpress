using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Erp.Tenancy.Contracts;

namespace Erp.Tenancy.Data.Access;

public enum PartnerState
{
    Active,
    Stopped,
}

[Audited("partner")]
public sealed class Partner : Row
{
    public RecordId Id { get; init; }
    public required string Name { get; set; }
    [Personal] public string? ContactName { get; set; }
    [Personal] public string? ContactPhone { get; set; }
    [Personal] public string? ContactEmail { get; set; }
    public PartnerState State { get; set; }
}

public enum ImplementerState
{
    Active,
    Stopped,
}

/// <summary>A person who sets companies up. It gives no access by itself: that is <see cref="AccessGrant"/>.</summary>
[Audited("implementer")]
public sealed class Implementer : Row
{
    public RecordId UserId { get; init; }

    /// <summary>Empty for a person of the platform's own team.</summary>
    public RecordId? PartnerId { get; set; }

    public string? Certificates { get; set; }
    public ImplementerState State { get; set; }
}

/// <summary>Production or sandbox. The company of the grant must be of the same kind.</summary>
public enum GrantArea
{
    Sandbox,
    Production,
}

[Audited("access_grant")]
public sealed class AccessGrant : Row
{
    public RecordId Id { get; init; }
    public RecordId UserId { get; init; }
    public int TenantId { get; init; }
    public GrantKind Kind { get; init; }
    public GrantArea Area { get; init; }
    public bool ReadOnly { get; init; }

    /// <summary>Module codes with a comma between them. Empty means every open module.</summary>
    public string? Modules { get; init; }

    public DateTime StartsAt { get; init; }

    /// <summary>Always set. There is no access without an end.</summary>
    public DateTime EndsAt { get; init; }

    public required string Reason { get; init; }
    public RecordId GrantedBy { get; init; }
    public DateTime? EndedAt { get; set; }
    public RecordId? EndedBy { get; set; }
}
