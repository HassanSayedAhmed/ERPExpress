using Erp.Kernel.Ids;

namespace Erp.Platform.Data.RowSecurity;

/// <summary>Rows of the settings tables of many companies, as <see cref="CrossCompanyReader"/> gives them. The Configuration module reads the texts.</summary>
public sealed record CompanyVersionRow(int TenantId, long Version);

public sealed record CompanyValueRow(
    int TenantId, RecordId Id, string Key, string Level, string ScopeId, string? Value, bool IsLocked, DateTime EffectiveFrom, RecordId ChangeId,
    bool IsRangeException);

public sealed record CompanyItemRow(int TenantId, RecordId Id, string ListKey, string Level, string ScopeId, string Code, string NameAr, string NameEn, string Fields);

public sealed record CompanyItemStateRow(
    int TenantId, RecordId Id, RecordId ItemId, string Level, string ScopeId, string? State, int? SortOrder, string? NameAr, string? NameEn, bool IsLocked,
    DateTime EffectiveFrom, RecordId ChangeId);
