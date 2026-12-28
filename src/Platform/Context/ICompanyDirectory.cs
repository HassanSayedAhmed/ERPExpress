using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Platform.Context;

/// <summary>One company as the base needs it.</summary>
/// <param name="StatusReason">Can say what a customer or a person did, so only the owner of the company may read it.</param>
/// <param name="MarketCode">Its settings of the market level come from here (010 settings-resolution §1).</param>
public sealed record CompanyRecord(
    CompanyPlace Place, Text2 Name, string TimeZone, TenantStatus Status, string? StatusReason, RecordId? OwnerUserId, string MarketCode)
{
    /// <summary>Read only for everybody.</summary>
    public bool IsClosed => Status == TenantStatus.Closed;
}

/// <summary>The list of companies. The Tenancy module supplies it.</summary>
public interface ICompanyDirectory
{
    Task<CompanyRecord?> FindAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<CompanyRecord>> FindManyAsync(IReadOnlyCollection<int> tenantIds, CancellationToken ct = default);

    /// <summary>The platform's own company (FR-004).</summary>
    Task<CompanyRecord?> FindPlatformAsync(CancellationToken ct = default);

    /// <summary>Every company, for jobs.</summary>
    Task<IReadOnlyList<CompanyRecord>> ListAsync(CancellationToken ct = default);
}
