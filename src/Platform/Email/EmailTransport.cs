using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Erp.Platform.Email;

/// <summary>The last step: a mail server, or a folder.</summary>
public interface IEmailTransport
{
    Task SendAsync(MimeMessage message, CancellationToken ct);
}

public sealed class FolderTransport(IOptions<EmailSettings> settings) : IEmailTransport
{
    public async Task SendAsync(MimeMessage message, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(message);
        Directory.CreateDirectory(settings.Value.Folder);
        await message.WriteToAsync(Path.Combine(settings.Value.Folder, $"{message.MessageId}.eml"), ct);
    }
}

public sealed class SmtpTransport(IOptions<EmailSettings> settings) : IEmailTransport
{
    public async Task SendAsync(MimeMessage message, CancellationToken ct)
    {
        var to = settings.Value;
        if (string.IsNullOrWhiteSpace(to.Host))
        {
            throw new InvalidOperationException("Set Email:Host, or Email:Folder on a developer's machine.");
        }

        var signsIn = !string.IsNullOrEmpty(to.User);
        if (signsIn && to.Security == EmailSecurity.None)
        {
            throw new InvalidOperationException("Email:Security None sends the password open. Use StartTls or Tls.");
        }

        using var client = new SmtpClient();
        var security = to.Security switch
        {
            EmailSecurity.StartTls => SecureSocketOptions.StartTls,
            EmailSecurity.Tls => SecureSocketOptions.SslOnConnect,
            _ => SecureSocketOptions.None,
        };
        await client.ConnectAsync(to.Host, to.Port, security, ct);
        if (signsIn)
        {
            await client.AuthenticateAsync(to.User, to.Password, ct);
        }

        await client.SendAsync(new SendRequest(message), ct);
        // The server has the email now. A fault while saying goodbye must not send it again.
        try
        {
            await client.DisconnectAsync(quit: true, ct);
        }
        catch (Exception e) when (e is IOException or ProtocolException or CommandException or OperationCanceledException)
        {
        }
    }
}
