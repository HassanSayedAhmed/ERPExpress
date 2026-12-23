using Erp.Platform.Context;

namespace Erp.Platform.Jobs;

/// <summary>
/// A job that runs once a day for each company, at an hour of the company's own time zone (T-09).
/// It can run again after a fault, so a second run must change nothing.
/// </summary>
public interface IDailyCompanyJob
{
    /// <summary>Such as seal_audit. It is part of the job's saved name.</summary>
    static abstract string Name { get; }

    static abstract TimeOnly At { get; }

    /// <summary>The scope is already in the company.</summary>
    Task RunAsync(CompanyRecord company, CancellationToken ct);
}

/// <summary>A registered daily job, as data for the worker.</summary>
public sealed record DailyJobType(string Name, TimeOnly At, Type Implementation);
