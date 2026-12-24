using System.Globalization;
using System.Net;
using System.Text;
using Erp.Kernel.Ids;
using Microsoft.AspNetCore.DataProtection;
using MimeKit;
using MimeKit.Text;

namespace Erp.Platform.Email;

/// <summary>What is encrypted in the table, in the language of the person.</summary>
internal sealed record EmailContent(string To, string Language, string Subject, string Body, string? Link)
{
    public static IDataProtector Protector(IDataProtectionProvider protection) => protection.CreateProtector("Erp.Email");

    /// <summary>The same id gives the same Message-Id, so a mail program can see that a repeat is a repeat.</summary>
    public MimeMessage ToMessage(RecordId id, DateTime now, EmailSettings settings)
    {
        if (!MailboxAddress.TryParse(settings.From, out var from))
        {
            throw new InvalidOperationException("Set Email:From, the address that people see as the sender.");
        }

        var message = new MimeMessage
        {
            Subject = Subject,
            Date = new DateTimeOffset(now),
            MessageId = string.Create(CultureInfo.InvariantCulture, $"{id.Value}@{from.Domain}"),
            Body = new MultipartAlternative
            {
                new TextPart(TextFormat.Plain) { Text = Link is null ? Body : $"{Body}\n\n{Link}" },
                new TextPart(TextFormat.Html) { Text = Html() },
            },
        };
        message.From.Add(new MailboxAddress(settings.FromName, from.Address));
        message.To.Add(new MailboxAddress("", To));
        // Asks mail programs not to answer it with "I am on holiday".
        message.Headers.Add("Auto-Submitted", "auto-generated");
        return message;
    }

    private string Html()
    {
        var html = new StringBuilder().Append(CultureInfo.InvariantCulture, $"<!doctype html><html lang=\"{Language}\" dir=\"{(Language == "ar" ? "rtl" : "ltr")}\"><head><meta charset=\"utf-8\"></head><body style=\"font:16px/1.7 Tahoma,Arial,sans-serif\">");
        foreach (var line in Body.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            html.Append(CultureInfo.InvariantCulture, $"<p>{WebUtility.HtmlEncode(line)}</p>");
        }

        if (Link is not null)
        {
            var link = WebUtility.HtmlEncode(Link);
            html.Append(CultureInfo.InvariantCulture, $"<p><a dir=\"ltr\" href=\"{link}\">{link}</a></p>");
        }

        return html.Append("</body></html>").ToString();
    }
}
