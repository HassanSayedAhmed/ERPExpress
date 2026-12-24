using System.ComponentModel;
using System.Globalization;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.Platform.Email;
using Erp.Platform.Events;
using Erp.Platform.Jobs;
using Hangfire;
using Hangfire.Storage;
using Microsoft.Extensions.Options;

namespace Erp.Worker.Jobs;

/// <summary>Delivers waiting events of every company, database by database.</summary>
public sealed class EventDeliveryJob(ICompanyDirectory companies, CrossCompanyReader reader, EventDispatcher dispatcher, IOptions<StoreSettings> stores, IClock clock)
{
    [DisplayName("Deliver waiting events")]
    [DisableConcurrentExecution(timeoutInSeconds: 1)]
    [AutomaticRetry(Attempts = 0)] // It runs again in a few seconds anyway.
    public async Task RunAsync(CancellationToken ct)
    {
        var waiting = new HashSet<int>();
        foreach (var store in stores.Value.Company.Keys)
        {
            waiting.UnionWith(await reader.CompaniesWithWaitingEventsAsync(store, clock.UtcNow, ct));
        }

        if (waiting.Count == 0)
        {
            return;
        }

        foreach (var company in await companies.FindManyAsync(waiting, ct))
        {
            await dispatcher.DeliverAsync(company.Place, ct);
        }
    }
}

/// <summary>Sends the emails that wait. The dispatcher plans the next try of each one itself.</summary>
public sealed class EmailDeliveryJob(EmailDispatcher dispatcher)
{
    [DisplayName("Send waiting emails")]
    [DisableConcurrentExecution(timeoutInSeconds: 1)]
    [AutomaticRetry(Attempts = 0)] // It runs again in a few seconds anyway.
    public Task RunAsync(CancellationToken ct) => dispatcher.SendWaitingAsync(ct);
}

/// <summary>Runs one daily job for one company, in a scope of that company.</summary>
public sealed class DailyJobRunner(IServiceScopeFactory scopes, IEnumerable<DailyJobType> jobs, ICompanyDirectory companies, IBackgroundJobClient queue)
{
    /// <summary>Each company is its own job, so a fault in one does not stop the others and only that one is tried again.</summary>
    [DisplayName("{0} for companies in {1}")]
    public async Task StartAsync(string name, string timeZone, CancellationToken ct)
    {
        foreach (var company in (await companies.ListAsync(ct)).Where(c => c.TimeZone == timeZone))
        {
            queue.Enqueue<DailyJobRunner>(r => r.RunAsync(name, company.Place.TenantId, CancellationToken.None));
        }
    }

    [DisplayName("{0} for company {1}")]
    [AutomaticRetry(Attempts = 5)]
    public async Task RunAsync(string name, int tenantId, CancellationToken ct)
    {
        var job = jobs.Single(j => j.Name == name);
        var company = (await companies.FindManyAsync([tenantId], ct)).Single();
        await using var scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CallContext>().Enter(company.Place);
        await ((IDailyCompanyJob)scope.ServiceProvider.GetRequiredService(job.Implementation)).RunAsync(company, ct);
    }
}

/// <summary>Keeps one entry for each daily job and each time zone that companies use.</summary>
public sealed class ScheduleJob(ICompanyDirectory companies, IEnumerable<DailyJobType> jobs, IRecurringJobManager recurring, JobStorage storage, WorkerSettings settings)
{
    private const string Daily = "daily:";

    [DisplayName("Update the schedule")]
    public async Task RunAsync(CancellationToken ct)
    {
        recurring.AddOrUpdate<ScheduleJob>("schedule", j => j.RunAsync(CancellationToken.None), Cron.Hourly);
        recurring.AddOrUpdate<EventDeliveryJob>(
            "events", j => j.RunAsync(CancellationToken.None), EverySeconds(settings.EventDeliverySeconds));
        recurring.AddOrUpdate<EmailDeliveryJob>(
            "emails", j => j.RunAsync(CancellationToken.None), EverySeconds(settings.EmailDeliverySeconds));

        var wanted = new HashSet<string>(StringComparer.Ordinal);
        var zones = (await companies.ListAsync(ct)).Select(c => c.TimeZone).Distinct().ToList();
        foreach (var job in jobs)
        {
            foreach (var zone in zones)
            {
                var id = $"{Daily}{job.Name}:{zone}";
                wanted.Add(id);
                recurring.AddOrUpdate<DailyJobRunner>(
                    id, r => r.StartAsync(job.Name, zone, CancellationToken.None), Cron.Daily(job.At.Hour, job.At.Minute),
                    new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(zone) });
            }
        }

        using var connection = storage.GetConnection();
        foreach (var old in connection.GetRecurringJobs().Where(j => j.Id.StartsWith(Daily, StringComparison.Ordinal) && !wanted.Contains(j.Id)))
        {
            recurring.RemoveIfExists(old.Id);
        }
    }

    private static string EverySeconds(int seconds) => string.Create(CultureInfo.InvariantCulture, $"*/{Math.Clamp(seconds, 1, 59)} * * * * *");
}

internal sealed class ScheduleAtStart(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ScheduleJob>().RunAsync(stoppingToken);
    }
}
