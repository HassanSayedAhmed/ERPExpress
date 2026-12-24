using System.Net;
using System.Net.Sockets;
using System.Text;
using Erp.Kernel.Values;
using Erp.Platform.Data;
using Erp.Platform.Email;
using Erp.TestKits;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using MimeKit;

namespace Erp.Platform.IntegrationTests;

/// <summary>T031: saved with its change or not at all, tried again, and nothing personal stays after it.</summary>
public sealed class EmailTests(TestDatabase database)
{
    private static readonly Text2 Subject = new("كود كلمة السر", "Your password code");
    private static readonly Text2 Body = new("الكود: 482913\nصالح لمدة 10 دقايق.", "Code: 482913\nIt works for 10 minutes.");

    [Fact]
    public async Task An_email_leaves_in_the_language_of_the_person_and_nothing_personal_stays()
    {
        var to = Address();
        await QueueAsync(Email(to, "ar") with { Link = new Uri("https://app.example.test/x?a=1&b=2") });
        await using var admin = await database.AsAdminAsync("platform");
        var waiting = (string)(await admin.AskAsync("select top 1 Content from plat.EmailMessage where State = 'Waiting' order by Id desc"))!;
        Assert.DoesNotContain("482913", waiting, StringComparison.Ordinal);
        Assert.DoesNotContain(to, waiting, StringComparison.Ordinal);

        await database.Services.GetRequiredService<EmailDispatcher>().SendWaitingAsync();
        var sent = Assert.Single(Sent(to));
        Assert.Equal(Subject.Ar, sent.Subject);
        Assert.Contains("482913", sent.TextBody, StringComparison.Ordinal);
        Assert.Contains("dir=\"rtl\"", sent.HtmlBody, StringComparison.Ordinal);
        Assert.Contains("href=\"https://app.example.test/x?a=1&amp;b=2\"", sent.HtmlBody, StringComparison.Ordinal);
        Assert.Equal(0, await admin.AskAsync("select count(*) from plat.EmailMessage where State = 'Sent' and Content is not null"));

        // A second run sends nothing again.
        await database.Services.GetRequiredService<EmailDispatcher>().SendWaitingAsync();
        Assert.Single(Sent(to));
    }

    [Fact]
    public async Task English_text_goes_from_left_to_right_and_is_never_read_as_html()
    {
        var to = Address();
        await QueueAsync(Email(to, "en") with { Body = new Text2("x", "Company <b>A&B</b>") });
        await database.Services.GetRequiredService<EmailDispatcher>().SendWaitingAsync();
        var sent = Assert.Single(Sent(to));
        Assert.Equal(Subject.En, sent.Subject);
        Assert.Contains("dir=\"ltr\"", sent.HtmlBody, StringComparison.Ordinal);
        Assert.Contains("Company &lt;b&gt;A&amp;B&lt;/b&gt;", sent.HtmlBody, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_email_is_saved_with_its_change_or_not_at_all()
    {
        var to = Address();
        await using var scope = database.Services.CreateAsyncScope();
        var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();
        await Assert.ThrowsAsync<InvalidOperationException>(() => sender.QueueAsync(Email(to, "ar")));
        await Assert.ThrowsAsync<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<PlatformStore>().InTransactionAsync(async ct =>
        {
            await sender.QueueAsync(Email(to, "ar"), ct);
            throw new InvalidOperationException("The change fails after the email.");
        }));
        await database.Services.GetRequiredService<EmailDispatcher>().SendWaitingAsync();
        Assert.Empty(Sent(to));
    }

    [Theory]
    [InlineData("")]
    [InlineData("no-at-sign")]
    [InlineData("a@example.test, b@example.test")]
    [InlineData("Name <a@example.test>")]
    [InlineData("a@example.test\r\nBcc: b@example.test")]
    public async Task Only_one_plain_address_is_taken(string to)
    {
        var fault = await Assert.ThrowsAsync<ArgumentException>(() => QueueAsync(Email(to, "ar")));
        Assert.DoesNotContain("example.test", fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_refused_email_is_tried_again_later_and_then_given_up()
    {
        await using var server = new SmallMailServer { Refuse = true };
        using var log = new KeptLines();
        await using var services = WithServer(server, maxTries: 2, log);
        var to = Address();
        var dispatcher = services.GetRequiredService<EmailDispatcher>();
        await QueueAsync(Email(to, "ar"), services);

        Assert.Equal(0, await dispatcher.SendWaitingAsync());
        Assert.Equal((EmailState.Waiting, 1), await StateAsync(services));
        Assert.Equal(1, server.Visits);
        // Not before its time.
        await dispatcher.SendWaitingAsync();
        Assert.Equal(1, server.Visits);

        database.Clock.Add(TimeSpan.FromMinutes(1));
        await dispatcher.SendWaitingAsync();
        Assert.Equal((EmailState.Failed, 2), await StateAsync(services));
        Assert.Equal(2, server.Visits);
        Assert.Contains(log.Lines, l => l.Contains("SmtpCommandException 550", StringComparison.Ordinal));
        Assert.DoesNotContain(log.Lines, l => l.Contains(to, StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_mail_server_that_comes_back_gets_the_email_once()
    {
        await using var server = new SmallMailServer { Refuse = true };
        await using var services = WithServer(server);
        var to = Address();
        var dispatcher = services.GetRequiredService<EmailDispatcher>();
        await QueueAsync(Email(to, "ar"), services);
        Assert.Equal(0, await dispatcher.SendWaitingAsync());

        server.Refuse = false;
        database.Clock.Add(TimeSpan.FromMinutes(1));
        Assert.Equal(1, await dispatcher.SendWaitingAsync());
        Assert.Equal(0, await dispatcher.SendWaitingAsync());
        var got = Assert.Single(server.Got);
        Assert.Contains(to, got.To, StringComparison.Ordinal);
        Assert.Contains("482913", MimeMessage.Load(new MemoryStream(Encoding.UTF8.GetBytes(got.Data))).TextBody, StringComparison.Ordinal);
        Assert.Equal((EmailState.Sent, 2), await StateAsync(services));
    }

    [Fact]
    public async Task An_old_code_is_not_sent()
    {
        var to = Address();
        await QueueAsync(Email(to, "ar") with { UseBefore = database.Clock.UtcNow.AddMinutes(10) });
        database.Clock.Add(TimeSpan.FromMinutes(10));
        await database.Services.GetRequiredService<EmailDispatcher>().SendWaitingAsync();
        Assert.Empty(Sent(to));
        Assert.Equal((EmailState.Failed, 0), await StateAsync(database.Services));
    }

    [Fact]
    public async Task A_password_never_goes_over_an_open_connection()
    {
        await using var server = new SmallMailServer();
        using var log = new KeptLines();
        await using var services = WithServer(server, maxTries: 1, log, s => s.User = "erp");
        await QueueAsync(Email(Address(), "ar"), services);
        Assert.Equal(0, await services.GetRequiredService<EmailDispatcher>().SendWaitingAsync());
        Assert.Equal(0, server.Visits);
        Assert.Contains(log.Lines, l => l.Contains(nameof(InvalidOperationException), StringComparison.Ordinal));
    }

    private static string Address() => $"person-{Guid.NewGuid():N}@example.test";

    private static NewEmail Email(string to, string language) => new("test", to, language, Subject, Body);

    private ServiceProvider WithServer(SmallMailServer server, int maxTries = 8, ILoggerProvider? log = null, Action<EmailSettings>? change = null) =>
        database.NewServices(s =>
        {
            s.Configure<EmailSettings>(e =>
            {
                (e.Folder, e.Host, e.Port, e.Security, e.MaxTries) = ("", "127.0.0.1", server.Port, EmailSecurity.None, maxTries);
                change?.Invoke(e);
            });
            if (log is not null)
            {
                s.AddLogging(l => l.SetMinimumLevel(LogLevel.Information).AddProvider(log));
            }
        }).BuildServiceProvider();

    private async Task QueueAsync(NewEmail email, IServiceProvider? services = null)
    {
        await using var scope = (services ?? database.Services).CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<PlatformStore>()
            .InTransactionAsync(ct => scope.ServiceProvider.GetRequiredService<IEmailSender>().QueueAsync(email, ct));
    }

    private static async Task<(EmailState, int)> StateAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var last = await scope.ServiceProvider.GetRequiredService<EmailContext>().Messages.AsNoTracking().OrderByDescending(m => m.Id).FirstAsync();
        return (last.State, last.Tries);
    }

    private List<MimeMessage> Sent(string to) => Directory.Exists(database.MailFolder)
        ? [.. Directory.GetFiles(database.MailFolder).Select(f => MimeMessage.Load(f)).Where(m => m.To.Mailboxes.Any(t => t.Address == to))]
        : [];
}

/// <summary>Speaks just enough SMTP to take one email at a time, or to refuse the person it is for.</summary>
internal sealed class SmallMailServer : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly Task _work;

    public SmallMailServer()
    {
        _listener.Start();
        _work = Task.Run(RunAsync);
    }

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    public bool Refuse { get; set; }

    public int Visits { get; private set; }

    public List<(string To, string Data)> Got { get; } = [];

    public async ValueTask DisposeAsync()
    {
        _listener.Stop();
        await _work;
        _listener.Dispose();
    }

    private async Task RunAsync()
    {
        while (true)
        {
            try
            {
                using var visitor = await _listener.AcceptTcpClientAsync();
                Visits++;
                await TalkAsync(visitor);
            }
            catch (IOException)
            {
                // The visitor left early.
            }
            catch (Exception e) when (e is SocketException or ObjectDisposedException)
            {
                return;
            }
        }
    }

    private async Task TalkAsync(TcpClient visitor)
    {
        using var reader = new StreamReader(visitor.GetStream(), Encoding.UTF8);
        await using var writer = new StreamWriter(visitor.GetStream(), new UTF8Encoding(false)) { NewLine = "\r\n", AutoFlush = true };
        await writer.WriteLineAsync("220 test");
        var to = "";
        while (await reader.ReadLineAsync() is { } line)
        {
            var word = line.Split(' ', ':')[0].ToUpperInvariant();
            if (word == "RCPT")
            {
                to = line;
                await writer.WriteLineAsync(Refuse ? $"550 {line} is not known here" : "250 ok");
            }
            else if (word == "DATA")
            {
                await writer.WriteLineAsync("354 go on");
                var data = new StringBuilder();
                while (await reader.ReadLineAsync() is { } part && part != ".")
                {
                    data.Append(part).Append("\r\n");
                }

                Got.Add((to, data.ToString()));
                await writer.WriteLineAsync("250 taken");
            }
            else
            {
                await writer.WriteLineAsync(word == "QUIT" ? "221 bye" : "250 ok");
                if (word == "QUIT")
                {
                    return;
                }
            }
        }
    }
}
