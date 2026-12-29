namespace Erp.Configuration.Changes;

internal static class Times
{
    /// <summary>
    /// A time with the 3 decimals that a row keeps. The database rounds, and a time that is rounded up would start a moment
    /// after its own save.
    /// </summary>
    public static DateTime Stored(DateTime time) => time.AddTicks(-(time.Ticks % TimeSpan.TicksPerMillisecond));
}
