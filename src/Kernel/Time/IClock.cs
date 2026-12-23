namespace Erp.Kernel.Time;

/// <summary>The only source of time (module-services §8). Tests move it.</summary>
public interface IClock
{
    /// <summary>Now, in UTC. Every stored time comes from here.</summary>
    DateTime UtcNow { get; }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}

public static class ClockExtensions
{
    /// <summary>A business date (an invoice date) is a plain date in the company's time zone.</summary>
    public static DateOnly Today(this IClock clock, TimeZoneInfo companyZone)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(clock.UtcNow, companyZone));
    }
}
