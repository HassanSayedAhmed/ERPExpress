using System.Globalization;
using System.Text.Json;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Erp.Platform.Email;

/// <summary>Sends the emails that wait. The worker runs it. An email can arrive twice after a crash, but it is never lost.</summary>
public sealed partial class EmailDispatcher(
    IServiceScopeFactory scopes, IEmailTransport transport, IDataProtectionProvider protection, IClock clock,
    IOptions<EmailSettings> settings, ILogger<EmailDispatcher> log)
{
    /// <summary>Tries each email whose time has come once. Gives the number that left.</summary>
    public async Task<int> SendWaitingAsync(CancellationToken ct = default)
    {
        var sent = 0;
        while (!ct.IsCancellationRequested)
        {
            await using var scope = scopes.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<EmailContext>();
            var now = clock.UtcNow;
            var next = await db.Messages.Where(m => m.State == EmailState.Waiting && m.NextTryAt <= now)
                .OrderBy(m => m.NextTryAt).ThenBy(m => m.Id).FirstOrDefaultAsync(ct);
            if (next is null)
            {
                break;
            }

            sent += await SendOneAsync(db, next, now, ct) ? 1 : 0;
        }

        return sent;
    }

    private async Task<bool> SendOneAsync(EmailContext db, EmailMessage email, DateTime now, CancellationToken ct)
    {
        if (email.UseBefore <= now)
        {
            await EndAsync(db, email, EmailState.Failed, "TooLate");
            return false;
        }

        // The next try is saved before this one starts. So a crash repeats it later, and a second worker does not take it now.
        email.Tries++;
        email.NextTryAt = now.AddMinutes(Math.Min(Math.Pow(2, email.Tries - 1), 60));
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DomainException e) when (e.Code == ErrorCode.ChangedByOther)
        {
            return false;
        }

        using var time = CancellationTokenSource.CreateLinkedTokenSource(ct);
        time.CancelAfter(TimeSpan.FromSeconds(Math.Clamp(settings.Value.TimeoutSeconds, 1, 50)));
        try
        {
            var content = JsonSerializer.Deserialize<EmailContent>(EmailContent.Protector(protection).Unprotect(email.Content!))!;
            using var message = content.ToMessage(email.Id, now, settings.Value);
            await transport.SendAsync(message, time.Token);
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            // The type only. A mail server often repeats the address in its answer.
            var error = e is SmtpCommandException refused
                ? string.Create(CultureInfo.InvariantCulture, $"{e.GetType().Name} {(int)refused.StatusCode}")
                : e.GetType().Name;
            LogFailed(log, email.Kind, email.Id, email.Tries, error);
            if (email.Tries >= settings.Value.MaxTries)
            {
                await EndAsync(db, email, EmailState.Failed, error);
            }
            else
            {
                email.Error = error;
                await db.SaveChangesAsync(ct);
            }

            return false;
        }

        email.SentAt = clock.UtcNow;
        await EndAsync(db, email, EmailState.Sent, null);
        return true;
    }

    /// <summary>Also when the worker is stopping: an email that left must not leave again.</summary>
    private static async Task EndAsync(EmailContext db, EmailMessage email, EmailState state, string? error)
    {
        (email.State, email.Content, email.Error) = (state, null, error);
        await db.SaveChangesAsync(CancellationToken.None);
    }

    [LoggerMessage(LogLevel.Error, "Email {Kind} {Id} was not sent, try {Tries}: {Error}")]
    private static partial void LogFailed(ILogger log, string kind, RecordId id, int tries, string error);
}
