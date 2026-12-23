using Erp.Kernel.Values;

namespace Erp.Platform.Context;

/// <summary>One company as the base needs it. <paramref name="IsClosed"/> means read only for everybody.</summary>
public sealed record CompanyRecord(CompanyPlace Place, Text2 Name, string TimeZone, bool IsClosed);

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
