using System.Text.Json;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Microsoft.AspNetCore.DataProtection;
using MimeKit;

namespace Erp.Platform.Email;

/// <summary>One email to one person, with its text in both languages. The person gets one of them.</summary>
/// <param name="Kind">Why it is sent, such as password_code. It is the only part that stays after the email is sent.</param>
/// <param name="Language">The language of the person: ar or en.</param>
/// <param name="Body">Plain text. Each line is a paragraph.</param>
public sealed record NewEmail(string Kind, string To, string Language, Text2 Subject, Text2 Body)
{
    /// <summary>Shown under the text, on its own line.</summary>
    public Uri? Link { get; init; }

    /// <summary>When the email becomes useless, such as the end of the code in it.</summary>
    public DateTime? UseBefore { get; init; }
}

public interface IEmailSender
{
    /// <summary>
    /// Only inside a transaction of the platform store: the change and its email are both saved, or none.
    /// The worker sends it some seconds later, and tries again when the mail server refuses.
    /// </summary>
    Task QueueAsync(NewEmail email, CancellationToken ct = default);
}

public sealed class EmailSender(EmailContext db, IDataProtectionProvider protection, IClock clock, IRecordIdMaker ids) : IEmailSender
{
    public async Task QueueAsync(NewEmail email, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(email);
        if (!db.Session.InTransaction)
        {
            throw new InvalidOperationException("Queue an email inside the transaction of the change.");
        }

        // The address is not in the message of the fault: faults go to the log.
        if (!MailboxAddress.TryParse(email.To, out var to) || to.Address != email.To)
        {
            throw new ArgumentException("This is not one plain email address.", nameof(email));
        }

        var isEnglish = email.Language == "en";
        string In(Text2 text) => isEnglish ? text.En : text.Ar;
        var content = new EmailContent(to.Address, isEnglish ? "en" : "ar", In(email.Subject), In(email.Body), email.Link?.AbsoluteUri);
        db.Messages.Add(new EmailMessage
        {
            Id = ids.Next(), Kind = email.Kind, Content = EmailContent.Protector(protection).Protect(JsonSerializer.Serialize(content)),
            NextTryAt = clock.UtcNow, UseBefore = email.UseBefore,
        });
        await db.SaveChangesAsync(ct);
    }
}
