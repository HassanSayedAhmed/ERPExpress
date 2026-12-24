using Erp.Platform.Data;
using Erp.Tenancy.Data.Access;
using Microsoft.EntityFrameworkCore;

namespace Erp.Tenancy.Data;

public sealed class TenancyContext(DbContextOptions<TenancyContext> options, StoreServices? services) : PlatformContext(options, services)
{
    private const string TenantNumbers = "TenantNumbers";

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<DataStore> DataStores => Set<DataStore>();
    public DbSet<StorefrontHost> Hosts => Set<StorefrontHost>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Implementer> Implementers => Set<Implementer>();
    public DbSet<AccessGrant> Grants => Set<AccessGrant>();

    protected override string Schema => "plat";

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);

        // The number is known before the save, so the audit line can carry it. Add a company with AddAsync.
        model.HasSequence<int>(TenantNumbers).StartsAt(1).IncrementsBy(1);
        model.Entity<Tenant>(e =>
        {
            e.ToTable("Tenant", t =>
            {
                t.HasCheckConstraint("CK_Tenant_Sandbox", "([Environment] = 'Sandbox' and [SandboxOfTenantId] is not null) or ([Environment] = 'Production' and [SandboxOfTenantId] is null)");
                t.HasCheckConstraint("CK_Tenant_Code", "[Code] not like '%[^a-z0-9-]%'");
            });
            e.Property(x => x.Id).UseHiLo(TenantNumbers);
            e.Property(x => x.Code).HasMaxLength(40).IsUnicode(false);
            e.Property(x => x.MarketCode).HasMaxLength(20).IsUnicode(false);
            e.Property(x => x.Country).HasMaxLength(2).IsUnicode(false);
            e.Property(x => x.BaseCurrency).HasMaxLength(3).IsUnicode(false);
            e.Property(x => x.OtherCurrencies).HasMaxLength(100).IsUnicode(false);
            e.Property(x => x.TimeZone).HasMaxLength(60).IsUnicode(false);
            e.Property(x => x.DefaultLanguage).HasMaxLength(2).IsUnicode(false);
            e.Property(x => x.TaxRegion).HasMaxLength(40);
            e.Property(x => x.FiscalYearStart).HasMaxLength(5).IsUnicode(false);
            e.Property(x => x.StatusReason).HasMaxLength(1000);
            e.Property(x => x.SchemaVersion).HasMaxLength(150).IsUnicode(false);
            e.Property(x => x.ProvisioningStep).HasMaxLength(60).IsUnicode(false);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasIndex(x => x.Kind).IsUnique().HasFilter("[Kind] = 'Platform'").HasDatabaseName("UX_Tenant_OnePlatform");
            e.HasIndex(x => x.SandboxOfTenantId).IsUnique().HasFilter("[SandboxOfTenantId] is not null");
            e.HasOne<Tenant>().WithMany().HasForeignKey(x => x.SandboxOfTenantId);
            e.HasOne<DataStore>().WithMany().HasForeignKey(x => x.DataStoreId);
        });
        model.Entity<DataStore>(e =>
        {
            e.ToTable("DataStore");
            e.Property(x => x.Name).HasMaxLength(60).IsUnicode(false);
            e.HasIndex(x => x.Name).IsUnique();
        });
        model.Entity<StorefrontHost>(e =>
        {
            e.ToTable("StorefrontHost");
            e.Property(x => x.Host).HasMaxLength(253).IsUnicode(false);
            e.Property(x => x.LastError).HasMaxLength(1000);
            e.HasIndex(x => x.Host).IsUnique();
            e.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId);
        });
        model.Entity<Partner>(e => e.ToTable("Partner"));
        model.Entity<Implementer>(e =>
        {
            e.ToTable("Implementer").HasKey(x => x.UserId);
            e.Property(x => x.Certificates).HasMaxLength(1000);
            e.HasOne<Partner>().WithMany().HasForeignKey(x => x.PartnerId);
        });
        model.Entity<AccessGrant>(e =>
        {
            e.ToTable("AccessGrant", t =>
            {
                t.HasCheckConstraint("CK_AccessGrant_Time", "[EndsAt] > [StartsAt]");
                t.HasCheckConstraint("CK_AccessGrant_Ended", "([State] = 'Ended' and [EndedAt] is not null) or ([State] <> 'Ended' and [EndedAt] is null)");
            });
            e.Property(x => x.Modules).HasMaxLength(400).IsUnicode(false);
            e.Property(x => x.Reason).HasMaxLength(1000);
            e.HasIndex(x => new { x.UserId, x.EndsAt });
            e.HasIndex(x => new { x.TenantId, x.EndsAt });
            e.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId);
        });
    }
}

public sealed class TenancyContextFactory : MigrationFactory<TenancyContext>;
