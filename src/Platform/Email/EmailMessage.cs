using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Platform.Email;

public enum EmailState
{
    Waiting,
    Sent,
    Failed,
}

/// <summary>An email that waits for the worker. What stays after it is sent tells only that it was sent, not to whom.</summary>
public sealed class EmailMessage : Row
{
    public RecordId Id { get; init; }

    /// <summary>Why it is sent, such as password_code.</summary>
    public required string Kind { get; init; }

    /// <summary>The address and the text, encrypted by the app: it can hold a code that opens an account. Empty when the email is sent or given up.</summary>
    public string? Content { get; set; }

    public EmailState State { get; set; }
    public int Tries { get; set; }
    public DateTime NextTryAt { get; set; }

    /// <summary>After this moment the email is useless, such as one with an old code, so it is not sent.</summary>
    public DateTime? UseBefore { get; init; }

    public DateTime? SentAt { get; set; }

    /// <summary>The type of the last fault. Never its text, which can hold the address.</summary>
    public string? Error { get; set; }
}

public sealed class EmailContext(DbContextOptions<EmailContext> options, StoreServices? services) : PlatformContext(options, services)
{
    public DbSet<EmailMessage> Messages => Set<EmailMessage>();

    protected override string Schema => "plat";

    protected override void Shape(ModelBuilder model)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Entity<EmailMessage>(e =>
        {
            e.ToTable("EmailMessage", t => t.HasCheckConstraint("CK_EmailMessage_Content", "([State] = 'Waiting' and [Content] is not null) or ([State] <> 'Waiting' and [Content] is null)"));
            e.Property(x => x.Kind).HasMaxLength(60).IsUnicode(false);
            e.Property(x => x.Content).HasMaxLength(-1).IsUnicode(false);
            e.Property(x => x.Error).HasMaxLength(100).IsUnicode(false);
            e.HasIndex(x => x.NextTryAt).HasFilter("[State] = 'Waiting'");
        });
    }
}

public sealed class EmailContextFactory : MigrationFactory<EmailContext>;
