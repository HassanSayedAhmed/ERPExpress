using Erp.Configuration.Catalogue.Data;
using Erp.Configuration.Catalogue.Lists.Data;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Resolution.Data;
using Erp.Configuration.SettingSets.Data;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Erp.Configuration.Data;

/// <summary>The catalogue, the general levels, the setting sets, and which company is on which (C-03).</summary>
public sealed class PlatformSettingsContext(DbContextOptions<PlatformSettingsContext> options, StoreServices? services) : PlatformContext(options, services)
{
    public DbSet<SettingDefinition> Definitions => Set<SettingDefinition>();
    public DbSet<SettingPolicy> Policies => Set<SettingPolicy>();
    public DbSet<FeatureDefinition> Features => Set<FeatureDefinition>();
    public DbSet<Market> Markets => Set<Market>();
    public DbSet<PlatformSettingValue> Values => Set<PlatformSettingValue>();
    public DbSet<OptionList> Lists => Set<OptionList>();
    public DbSet<PlatformOptionItem> Items => Set<PlatformOptionItem>();
    public DbSet<PlatformOptionState> ItemStates => Set<PlatformOptionState>();
    public DbSet<SettingSet> Sets => Set<SettingSet>();
    public DbSet<SettingSetVersion> SetVersions => Set<SettingSetVersion>();
    public DbSet<SettingSetValue> SetValues => Set<SettingSetValue>();
    public DbSet<TenantSettingSet> CompanySets => Set<TenantSettingSet>();
    public DbSet<PlatformSettingChange> Changes => Set<PlatformSettingChange>();
    public DbSet<ChangeBatch> Batches => Set<ChangeBatch>();
    public DbSet<ChangeBatchLine> BatchLines => Set<ChangeBatchLine>();
    public DbSet<PlatformConfigVersion> Versions => Set<PlatformConfigVersion>();

    protected override string Schema => "plat";

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        CatalogueShape.Apply(model);
        OptionShape.ApplyPlatform(model);
        ValueShapes.ApplyPlatform(model);
        SettingSetShape.Apply(model);
        ChangeShape.ApplyPlatform(model);
    }

    protected override void CheckChanges(IReadOnlyList<EntityEntry> changes)
    {
        StartsOnRules.Check(changes, Services.Clock.UtcNow);
        ChangeShape.Check(changes);
        SettingSetShape.Check(ChangeTracker, changes);
    }
}

/// <summary>The values of one company and of what is under it. They move with the company to another database.</summary>
public sealed class CompanySettingsContext(DbContextOptions<CompanySettingsContext> options, StoreServices? services) : CompanyContext(options, services)
{
    public DbSet<SettingValue> Values => Set<SettingValue>();
    public DbSet<RecordSettingValue> RecordValues => Set<RecordSettingValue>();
    public DbSet<OptionItem> Items => Set<OptionItem>();
    public DbSet<OptionState> ItemStates => Set<OptionState>();
    public DbSet<SettingChange> Changes => Set<SettingChange>();
    public DbSet<CompanyConfigVersion> Versions => Set<CompanyConfigVersion>();

    protected override string Schema => "cfg";

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        ValueShapes.ApplyCompany(model);
        OptionShape.ApplyCompany(model);
        ChangeShape.ApplyCompany(model);
    }

    protected override void CheckChanges(IReadOnlyList<EntityEntry> changes)
    {
        StartsOnRules.Check(changes, Services.Clock.UtcNow);
        ChangeShape.Check(changes);
    }
}

public sealed class PlatformSettingsContextFactory : MigrationFactory<PlatformSettingsContext>;

public sealed class CompanySettingsContextFactory : MigrationFactory<CompanySettingsContext>;
