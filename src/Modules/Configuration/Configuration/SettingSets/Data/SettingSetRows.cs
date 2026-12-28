using Erp.Configuration.Catalogue.Data;
using Erp.Configuration.Data;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Erp.Configuration.SettingSets.Data;

public enum SetKind
{
    /// <summary>A contract «التعاقد».</summary>
    Profile,
    BusinessType,
}

public enum SetStatus
{
    Active,

    /// <summary>Not while a company is on it.</summary>
    Archived,
}

/// <summary>A named group of values: a contract profile or a business type (C-05).</summary>
public sealed class SettingSet : Row
{
    public RecordId Id { get; init; }
    public SetKind Kind { get; init; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }

    /// <summary>Empty: for every market.</summary>
    public string? MarketCode { get; init; }

    public SetStatus Status { get; set; }
    public RecordId? CopiedFromId { get; init; }
}

public enum SetVersionStatus
{
    Draft,
    PendingApproval,

    /// <summary>It never changes again: companies point to it.</summary>
    Published,
}

/// <summary>What happens to the company when the contract ends.</summary>
public enum ContractEndAction
{
    Renew,
    DefaultProfile,
    ReadOnly,
}

public sealed class SettingSetVersion : Row
{
    public RecordId Id { get; init; }
    public RecordId SetId { get; init; }
    public int VersionNo { get; init; }
    public SetVersionStatus Status { get; set; }
    public DateOnly? StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    public ContractEndAction EndAction { get; set; }
    public string? SupportLevel { get; set; }

    /// <summary>For a business type: custom fields, words, roles and accounts of a new company.</summary>
    public RecordId? StarterPackageId { get; set; }

    public DateTime? PublishedAt { get; set; }
    public RecordId? ChangeId { get; set; }
}

public sealed class SettingSetValue : Row
{
    public RecordId VersionId { get; init; }
    public required string Key { get; init; }
    public required string Value { get; set; }
    public bool IsLocked { get; set; }
}

/// <summary>Which version a company is on, from which time. The one in force is found as for a value.</summary>
public sealed class TenantSettingSet : Row, IStartsOn
{
    public RecordId Id { get; init; }
    public int TenantId { get; init; }
    public SetKind Kind { get; init; }
    public RecordId VersionId { get; init; }
    public DateTime EffectiveFrom { get; init; }

    /// <summary>The company got it when it was created. It cannot be cancelled, so a company always has one of each kind (FR-032).</summary>
    public bool IsFirst { get; init; }

    public DateOnly? ContractStart { get; init; }
    public DateOnly? ContractEnd { get; init; }
    public ContractEndAction? EndAction { get; init; }
    public DateTime? CancelledAt { get; set; }
    public RecordId ChangeId { get; init; }
}

internal static class SettingSetShape
{
    public static void Apply(ModelBuilder model)
    {
        model.Entity<SettingSet>(e =>
        {
            e.ToTable("SettingSet").HasKey(x => x.Id);
            e.Property(x => x.MarketCode).HasMaxLength(CatalogueShape.ScopeLength).IsUnicode(false);
            e.HasOne<Market>().WithMany().HasForeignKey(x => x.MarketCode);
            e.HasOne<SettingSet>().WithMany().HasForeignKey(x => x.CopiedFromId);
        });
        model.Entity<SettingSetVersion>(e =>
        {
            e.ToTable("SettingSetVersion", t =>
            {
                t.HasCheckConstraint("CK_SettingSetVersion_Published", "[Status] <> 'Published' or [PublishedAt] is not null");
                t.HasCheckConstraint("CK_SettingSetVersion_Dates", "[EndsOn] is null or [StartsOn] is null or [EndsOn] >= [StartsOn]");
            }).HasKey(x => x.Id);
            e.Property(x => x.SupportLevel).HasMaxLength(40);
            e.HasIndex(x => new { x.SetId, x.VersionNo }).IsUnique();
            e.HasOne<SettingSet>().WithMany().HasForeignKey(x => x.SetId);
        });
        model.Entity<SettingSetValue>(e =>
        {
            e.ToTable("SettingSetValue", t => t.HasCheckConstraint("CK_SettingSetValue_Value", "isjson([Value], value) = 1")).HasKey(x => new { x.VersionId, x.Key });
            e.Property(x => x.Key).HasMaxLength(CatalogueShape.KeyLength).IsUnicode(false);
            e.Property(x => x.Value).HasMaxLength(-1);
            e.HasOne<SettingSetVersion>().WithMany().HasForeignKey(x => x.VersionId);
            e.HasOne<SettingDefinition>().WithMany().HasForeignKey(x => x.Key);
        });
        model.Entity<TenantSettingSet>(e =>
        {
            e.ToTable("TenantSettingSet", t =>
            {
                t.NotCancelledAfterStart("TenantSettingSet");
                t.HasCheckConstraint("CK_TenantSettingSet_First", "[IsFirst] = 0 or [CancelledAt] is null");
                t.HasCheckConstraint("CK_TenantSettingSet_Dates", "[ContractEnd] is null or [ContractStart] is null or [ContractEnd] >= [ContractStart]");
            }).HasKey(x => x.Id);
            e.HasIndex(x => new { x.TenantId, x.Kind, x.EffectiveFrom, x.Id });
            e.HasIndex(x => new { x.TenantId, x.Kind }).IsUnique().HasFilter("[IsFirst] = 1").HasDatabaseName("UX_TenantSettingSet_OneFirst");
            e.HasOne<SettingSetVersion>().WithMany().HasForeignKey(x => x.VersionId);
        });
    }

    /// <summary>A published version and its values never change (C-05).</summary>
    public static void Check(ChangeTracker tracker, IReadOnlyList<EntityEntry> changes)
    {
        foreach (var change in changes)
        {
            var version = change.Entity switch
            {
                SettingSetVersion => change.State == EntityState.Added ? null : change,
                SettingSetValue value => tracker.Entries<SettingSetVersion>().SingleOrDefault(v => v.Entity.Id == value.VersionId)
                    ?? throw new InvalidOperationException("Read the version before its values, so that this check can see if it is published."),
                _ => null,
            };
            if (version is { State: not EntityState.Added } && version.Property(nameof(SettingSetVersion.Status)).OriginalValue is SetVersionStatus.Published)
            {
                throw new InvalidOperationException("A published version never changes. Make a new one.");
            }
        }
    }
}
