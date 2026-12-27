namespace Erp.Platform.Context;

/// <summary>The account status of a company (FR-003, data-model "Tenant"). The status of a storefront is another one.</summary>
public enum TenantStatus
{
    Preparing,
    Active,
    PausedByTenant,
    UnderReview,
    Closed,
}
