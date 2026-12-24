using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Access.Data.Platform;

public enum UserState
{
    /// <summary>Invited. There is no password yet.</summary>
    Invited,
    Active,
    Disabled,
}

/// <summary>One person, the same in every company (T-10).</summary>
[Audited("user")]
public sealed class User : Row
{
    public RecordId Id { get; init; }
    [Personal] public required string Name { get; set; }

    /// <summary>Small letters, no spaces around it.</summary>
    [Personal] public string? Email { get; set; }

    /// <summary>With the country code, digits only.</summary>
    [Personal] public string? Phone { get; set; }

    [Secret] public string? PasswordHash { get; set; }

    /// <summary>Encrypted by the app. The key is outside the database.</summary>
    [Secret] public string? SecondFactorSecret { get; set; }

    /// <summary>True after the person proved the first code.</summary>
    public bool SecondFactorOn { get; set; }

    /// <summary>The last code that worked, so nobody can use it again.</summary>
    [NotAudited] public long SecondFactorLastStep { get; set; }

    public string Language { get; set; } = "ar";
    public UserState State { get; set; }

    /// <summary>After too many wrong passwords, nobody signs in before this moment. A new password opens it (FR-008).</summary>
    public DateTime? LockedUntil { get; set; }
}

public enum CodeChannel
{
    Email,
    Whatsapp,
}

/// <summary>
/// The code for a forgotten password (FR-008). A person has one row, so a new code takes the place of the one before it,
/// and two codes can never work at the same time.
/// </summary>
public sealed class SignInCode : Row
{
    public RecordId UserId { get; init; }

    /// <summary>Made by the password hasher. Six digits are few, so a plain hash would give the code away.</summary>
    public required string CodeHash { get; set; }

    public CodeChannel Channel { get; set; }

    /// <summary>Wrong tries on this code.</summary>
    public int Tries { get; set; }

    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
}

public enum SessionKind
{
    Web,
    App,
    Preview,
}

/// <summary>A signed-in person on one device. The key itself is only on the device; here is its hash.</summary>
public sealed class Session : Row
{
    public RecordId Id { get; init; }
    public required string KeyHash { get; set; }
    public RecordId UserId { get; init; }
    public SessionKind Kind { get; init; }

    /// <summary>Set for the agent app: that session works in one company only.</summary>
    public int? TenantId { get; init; }

    public string? DeviceId { get; init; }

    /// <summary>This person must give a second factor.</summary>
    public bool NeedsSecondFactor { get; init; }

    public DateTime? SecondFactorAt { get; set; }
    public DateTime LastSeenAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string? EndReason { get; set; }
}

public enum MembershipState
{
    Invited,
    Active,
    Disabled,
}

/// <summary>Which companies a person can open. The roles are in the company store.</summary>
[Audited("membership")]
public sealed class Membership : Row
{
    public RecordId UserId { get; init; }
    public int TenantId { get; init; }
    public MembershipState State { get; set; }
}

[Audited("invitation")]
public sealed class Invitation : Row
{
    public RecordId Id { get; init; }
    public int TenantId { get; init; }
    public RecordId UserId { get; init; }
    [Personal] public string? Email { get; init; }
    [Personal] public string? Phone { get; init; }
    public string? RoleKey { get; init; }
    [Secret] public required string CodeHash { get; init; }
    public DateTime ExpiresAt { get; init; }
    public DateTime? UsedAt { get; set; }
}

public sealed class PeopleContext(DbContextOptions<PeopleContext> options, StoreServices? services) : PlatformContext(options, services)
{
    private const int HashLength = 64;

    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<SignInCode> SignInCodes => Set<SignInCode>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Invitation> Invitations => Set<Invitation>();

    protected override string Schema => "plat";

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Entity<User>(e =>
        {
            e.ToTable("User");
            e.Property(x => x.Email).HasMaxLength(254);
            e.Property(x => x.Phone).HasMaxLength(20).IsUnicode(false);
            e.Property(x => x.PasswordHash).HasMaxLength(400).IsUnicode(false);
            e.Property(x => x.SecondFactorSecret).HasMaxLength(1000).IsUnicode(false);
            e.Property(x => x.Language).HasMaxLength(2).IsUnicode(false);
            e.HasIndex(x => x.Email).IsUnique().HasFilter("[Email] is not null");
            e.HasIndex(x => x.Phone).IsUnique().HasFilter("[Phone] is not null");
        });
        model.Entity<Session>(e =>
        {
            e.ToTable("Session");
            e.Property(x => x.KeyHash).HasMaxLength(HashLength).IsUnicode(false);
            e.Property(x => x.DeviceId).HasMaxLength(100).IsUnicode(false);
            e.Property(x => x.EndReason).HasMaxLength(60).IsUnicode(false);
            e.HasIndex(x => x.KeyHash).IsUnique();
            e.HasIndex(x => x.UserId).HasFilter("[EndedAt] is null");
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
        });
        model.Entity<SignInCode>(e =>
        {
            e.ToTable("SignInCode").HasKey(x => x.UserId);
            e.Property(x => x.CodeHash).HasMaxLength(400).IsUnicode(false);
            e.HasOne<User>().WithOne().HasForeignKey<SignInCode>(x => x.UserId);
        });
        model.Entity<Membership>(e =>
        {
            e.ToTable("Membership").HasKey(x => new { x.UserId, x.TenantId });
            e.HasIndex(x => new { x.TenantId, x.State });
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
        });
        model.Entity<Invitation>(e =>
        {
            e.ToTable("Invitation");
            e.Property(x => x.Email).HasMaxLength(254);
            e.Property(x => x.Phone).HasMaxLength(20).IsUnicode(false);
            e.Property(x => x.RoleKey).HasMaxLength(60).IsUnicode(false);
            e.Property(x => x.CodeHash).HasMaxLength(HashLength).IsUnicode(false);
            e.HasIndex(x => x.CodeHash).IsUnique();
            e.HasIndex(x => new { x.TenantId, x.UserId });
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
        });
    }
}

public sealed class PeopleContextFactory : MigrationFactory<PeopleContext>;
