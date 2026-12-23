using Erp.Kernel.Time;

namespace Erp.Kernel.Ids;

public interface IRecordIdMaker
{
    RecordId Next();
}

/// <summary>Makes ids that always grow on one server. Each running process needs its own server number.</summary>
public sealed class RecordIdMaker : IRecordIdMaker
{
    public const int MaxServer = (1 << ServerBits) - 1;

    private const int ServerBits = 10;
    private const int CounterBits = 12;
    private const long MaxCounter = (1L << CounterBits) - 1;

    /// <summary>41 bits of milliseconds from here last until 2095. Never change this date.</summary>
    private static readonly DateTime Start = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly IClock _clock;
    private readonly long _server;
    private readonly Lock _lock = new();
    private long _lastMoment = -1;
    private long _counter;

    public RecordIdMaker(IClock clock, int server)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentOutOfRangeException.ThrowIfNegative(server);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(server, MaxServer);
        _clock = clock;
        _server = server;
    }

    public RecordId Next()
    {
        lock (_lock)
        {
            // If the clock goes back, or one millisecond is full, keep counting from the last moment.
            // Ids stay unique and in order without waiting.
            var moment = Math.Max((long)(_clock.UtcNow - Start).TotalMilliseconds, _lastMoment);
            if (moment < 0)
            {
                throw new InvalidOperationException("The clock is before 2026.");
            }

            if (moment == _lastMoment && ++_counter > MaxCounter)
            {
                moment++;
            }

            if (moment != _lastMoment)
            {
                _lastMoment = moment;
                _counter = 0;
            }

            return new RecordId((moment << (ServerBits + CounterBits)) | (_server << CounterBits) | _counter);
        }
    }
}
