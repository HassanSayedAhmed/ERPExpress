using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Configuration.Catalogue.Data;

public enum SettingOrigin
{
    /// <summary>From the manifest of a module.</summary>
    Module,

    /// <summary>Added by the admin (C-15).</summary>
    Admin,
}

public enum SettingStatus
{
    Draft,
    Published,

    /// <summary>No module reads it any more. Its values and its history stay.</summary>
    Archived,
}

/// <summary>One key of the catalogue. The loader writes the ones of the modules at each release.</summary>
public sealed class SettingDefinition : Row
{
    public required string Key { get; init; }

    /// <summary>The ST number. Several keys may share one (C-02).</summary>
    public required string CatalogueId { get; set; }

    public required string Module { get; set; }
    public required string Group { get; set; }
    public int SortOrder { get; set; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public required string EffectAr { get; set; }
    public required string EffectEn { get; set; }
    public required string ExampleAr { get; set; }
    public required string ExampleEn { get; set; }
    public SettingKind Kind { get; set; }

    /// <summary>A <see cref="ValueShape"/>.</summary>
    public required string ValueSchema { get; set; }

    /// <summary>JSON. A key without it cannot be published.</summary>
    public string? DefaultValue { get; set; }

    /// <summary>A <see cref="ValueRange"/>.</summary>
    public required string Range { get; set; }

    public SettingLevel MostGeneralLevel { get; set; }
    public SettingLevel MostSpecificLevel { get; set; }

    /// <summary>True only for tax, invoices and numbering (settings-resolution §1).</summary>
    public bool AllowsLegalEntity { get; set; }

    /// <summary>A JSON list of record kinds. Empty: no record has its own value.</summary>
    public required string RecordTypes { get; set; }

    public ChangeRule ChangeRule { get; set; }
    public SettingOwner ChangeableBy { get; set; }

    /// <summary>For the switch of a feature. The style in force always comes from ST-002.</summary>
    public ClosedStyle? ClosedStyle { get; set; }

    /// <summary>A JSON list of keys.</summary>
    public required string DependsOn { get; set; }

    /// <summary>The web apps get the value.</summary>
    public bool ForScreens { get; set; }

    public SettingOrigin Origin { get; init; }
    public SettingStatus Status { get; set; }
}

/// <summary>Who may change a setting, its range, and whether companies see it, at one place. An empty field inherits.</summary>
public sealed class SettingPolicy : Row, IStartsOn
{
    public RecordId Id { get; init; }
    public required string Key { get; init; }
    public SettingLevel Level { get; init; }
    public required string ScopeId { get; init; }
    public SettingOwner? ChangeableBy { get; init; }
    public bool? VisibleToCompany { get; init; }

    /// <summary>It can only make the range above it narrower.</summary>
    public string? Range { get; init; }

    public DateTime EffectiveFrom { get; init; }
    public DateTime? CancelledAt { get; set; }
    public RecordId ChangeId { get; init; }
}

/// <summary>What can be open or closed (C-10).</summary>
public sealed class FeatureDefinition : Row
{
    public required string Key { get; init; }
    public string? ParentKey { get; set; }
    public required string Module { get; set; }
    public FeatureLevel Level { get; set; }
    public string? SwitchKey { get; set; }

    /// <summary>A JSON list of feature keys.</summary>
    public required string Needs { get; set; }

    /// <summary>It has no switch: the settings screens of the platform admin and the four fixed rules.</summary>
    public bool IsProtected { get; set; }
}

public enum MarketStatus
{
    Draft,
    On,
    Off,
}

public sealed class Market : Row
{
    public required string Code { get; init; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public required string CountryCode { get; set; }
    public required string Currency { get; set; }
    public required string PhoneFormat { get; set; }
    public required string AddressModel { get; set; }
    public required string TimeZone { get; set; }

    /// <summary>Codes with a comma between them.</summary>
    public required string Languages { get; set; }

    /// <summary>On only when each amount has a value in its currency (C-02).</summary>
    public MarketStatus Status { get; set; }
}

internal static class CatalogueShape
{
    public const int KeyLength = 100;
    public const int ScopeLength = 40;

    private static readonly string[] LongTexts = ["EffectAr", "EffectEn", "ExampleAr", "ExampleEn"];
    private static readonly string[] JsonColumns = ["ValueSchema", "Range", "RecordTypes", "DependsOn"];
    private static readonly string[] FeatureKeys = ["Key", "ParentKey", "Module", "SwitchKey"];

    public static void Apply(ModelBuilder model)
    {
        model.Entity<SettingDefinition>(e =>
        {
            e.ToTable("SettingDefinition", t =>
            {
                t.HasCheckConstraint("CK_SettingDefinition_Default", "[DefaultValue] is not null or [Status] = 'Draft'");
                t.HasCheckConstraint("CK_SettingDefinition_IsJson", "[DefaultValue] is null or isjson([DefaultValue], value) = 1");
            }).HasKey(x => x.Key);
            e.Property(x => x.Key).HasMaxLength(KeyLength).IsUnicode(false);
            e.Property(x => x.CatalogueId).HasMaxLength(20).IsUnicode(false);
            e.Property(x => x.Module).HasMaxLength(KeyLength).IsUnicode(false);
            foreach (var text in LongTexts)
            {
                e.Property(text).HasMaxLength(1000);
            }

            e.Property(x => x.DefaultValue).HasMaxLength(-1);
            foreach (var json in JsonColumns)
            {
                e.Property(json).HasColumnType("json");
            }

            e.HasIndex(x => x.CatalogueId);
        });
        model.Entity<SettingPolicy>(e =>
        {
            e.ToTable("SettingPolicy", t => t.NotCancelledAfterStart("SettingPolicy")).HasKey(x => x.Id);
            e.Property(x => x.Key).HasMaxLength(KeyLength).IsUnicode(false);
            e.Property(x => x.ScopeId).HasMaxLength(ScopeLength).IsUnicode(false);
            e.Property(x => x.Range).HasColumnType("json");
            e.HasIndex(x => new { x.Key, x.Level, x.ScopeId, x.EffectiveFrom, x.Id });
            e.HasOne<SettingDefinition>().WithMany().HasForeignKey(x => x.Key);
        });
        model.Entity<FeatureDefinition>(e =>
        {
            e.ToTable("FeatureDefinition", t => t.HasCheckConstraint("CK_FeatureDefinition_Protected", "[IsProtected] = 0 or [SwitchKey] is null")).HasKey(x => x.Key);
            foreach (var key in FeatureKeys)
            {
                e.Property(key).HasMaxLength(KeyLength).IsUnicode(false);
            }

            e.Property(x => x.Needs).HasColumnType("json");
            e.HasOne<FeatureDefinition>().WithMany().HasForeignKey(x => x.ParentKey);
            e.HasOne<SettingDefinition>().WithMany().HasForeignKey(x => x.SwitchKey);
        });
        model.Entity<Market>(e =>
        {
            e.ToTable("Market").HasKey(x => x.Code);
            e.Property(x => x.Code).HasMaxLength(ScopeLength).IsUnicode(false);
            e.Property(x => x.CountryCode).HasMaxLength(2).IsUnicode(false);
            e.Property(x => x.Currency).HasMaxLength(3).IsUnicode(false);
            e.Property(x => x.PhoneFormat).HasMaxLength(100).IsUnicode(false);
            e.Property(x => x.AddressModel).HasMaxLength(40).IsUnicode(false);
            e.Property(x => x.TimeZone).HasMaxLength(60).IsUnicode(false);
            e.Property(x => x.Languages).HasMaxLength(40).IsUnicode(false);
        });
    }
}
