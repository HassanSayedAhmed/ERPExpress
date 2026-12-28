using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Erp.Platform.Data;

namespace Erp.Tenancy.Data;

public enum TenantKind
{
    Client,
    Platform,
}

public enum TenantEnvironment
{
    Production,
    Sandbox,
}

/// <summary>A client company, its sandbox, or the platform's own company (data-model "Tenant").</summary>
[Audited("tenant", Label = nameof(Code))]
public sealed class Tenant : Row
{
    /// <summary>32 bits, because it comes first in every key of the company store (T-06).</summary>
    public int Id { get; private set; }

    public required string Code { get; init; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public TenantKind Kind { get; init; }
    public TenantEnvironment Environment { get; init; }
    public int? SandboxOfTenantId { get; init; }
    public required string MarketCode { get; set; }
    public required string Country { get; set; }
    public required string BaseCurrency { get; set; }

    /// <summary>Currency codes with a comma between them.</summary>
    public string OtherCurrencies { get; set; } = "";

    /// <summary>An IANA name, such as Africa/Cairo.</summary>
    public required string TimeZone { get; set; }

    public required string DefaultLanguage { get; set; }
    public string? TaxRegion { get; set; }

    /// <summary>Month and day, such as 01-01.</summary>
    public string FiscalYearStart { get; set; } = "01-01";

    public TenantStatus Status { get; set; }
    public string? StatusReason { get; set; }
    public RecordId? StatusBy { get; set; }
    public RecordId? OwnerUserId { get; set; }
    public DateOnly? GoLiveOn { get; set; }
    public RecordId DataStoreId { get; set; }

    /// <summary>The last update that the database of this company got.</summary>
    [NotAudited] public string? SchemaVersion { get; set; }

    /// <summary>The last finished step of making the company. A stopped creation goes on from here (T-04).</summary>
    [NotAudited] public string? ProvisioningStep { get; set; }
}

public enum DataStoreKind
{
    Shared,
    Dedicated,
}

public enum DataStoreState
{
    Active,

    /// <summary>The Migrator is changing its tables now, or it was stopped in the middle.</summary>
    Updating,

    /// <summary>The last update stopped with a fault. The Migrator says which one.</summary>
    Failed,
}

[Audited("data_store", Label = nameof(Name))]
public sealed class DataStore : Row
{
    public RecordId Id { get; init; }

    /// <summary>The name of a connection in the server's settings. The secret is never in the database.</summary>
    public required string Name { get; init; }

    public DataStoreKind Kind { get; init; }

    /// <summary>The Migrator writes it at each update.</summary>
    [NotAudited] public DataStoreState State { get; set; }

    /// <summary>In bytes, as the server itself says. No code holds the number (T-03). Null until it is read, or when there is no limit.</summary>
    [NotAudited] public long? SizeLimit { get; set; }

    [NotAudited] public DateTime? LastBackupAt { get; set; }
}

public enum HostState
{
    Pending,
    Active,
    Failed,
}

/// <summary>A visit starts with only a host name, so this table tells whose it is.</summary>
[Audited("storefront_host", Label = nameof(Host))]
public sealed class StorefrontHost : Row
{
    public RecordId Id { get; init; }
    public required string Host { get; init; }
    public int TenantId { get; init; }
    public RecordId StorefrontId { get; init; }
    public bool IsPrimary { get; set; }
    public HostState State { get; set; }
    [NotAudited] public DateTime? LastCheckAt { get; set; }
    public string? LastError { get; set; }
}
