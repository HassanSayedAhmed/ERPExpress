using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Events;
using Erp.Platform.Jobs;
using Microsoft.EntityFrameworkCore;

namespace Erp.Platform.Http;

/// <summary>Nobody repeats a call after days, so its saved answer does not stay.</summary>
public sealed class ForgetOldAnswersJob(EventContext db, IClock clock) : IDailyCompanyJob
{
    private const int KeepDays = 3;

    public static string Name => "forget_old_answers";

    public static TimeOnly At => new(4, 0);

    public Task RunAsync(CompanyRecord company, CancellationToken ct)
    {
        var before = clock.UtcNow.AddDays(-KeepDays);
        return db.Calls.Where(c => c.CreatedAt < before).ExecuteDeleteAsync(ct);
    }
}
