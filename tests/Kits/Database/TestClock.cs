using Erp.Kernel.Time;

namespace Erp.TestKits;

/// <summary>The real time plus what a test adds, so a test can move to tomorrow.</summary>
public sealed class TestClock : IClock
{
    private TimeSpan _added;

    public DateTime UtcNow => DateTime.UtcNow + _added;

    public void Add(TimeSpan time) => _added += time;
}
