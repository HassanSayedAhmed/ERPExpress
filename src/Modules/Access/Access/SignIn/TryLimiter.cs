using Erp.Kernel.Errors;
using Erp.Kernel.Time;
using Microsoft.Extensions.Options;

namespace Erp.Access.SignIn;

/// <summary>Counts wrong tries for one login or one person. It is in memory, because there is one API process (plan.md).</summary>
public sealed class TryLimiter(IClock clock, IOptions<SignInSettings> settings)
{
    private const int CleanAbove = 10_000;

    private readonly Dictionary<string, (int Count, DateTime Until)> _wrong = [];
    private readonly Lock _lock = new();

    /// <summary>
    /// Counts the try before it is checked, so many tries at the same moment cannot pass together. The wait is counted from
    /// the last try that was allowed. Gives true for that last one.
    /// </summary>
    public bool Take(string who)
    {
        lock (_lock)
        {
            var now = clock.UtcNow;
            if (_wrong.Count > CleanAbove)
            {
                foreach (var old in _wrong.Where(w => w.Value.Until <= now).Select(w => w.Key).ToList())
                {
                    _wrong.Remove(old);
                }
            }

            var (count, until) = _wrong.TryGetValue(who, out var found) && found.Until > now ? found : (0, now + settings.Value.TriesTime);
            if (count >= settings.Value.MaxTries)
            {
                throw new DomainException(ErrorCode.TooManyTries);
            }

            var isLast = count + 1 >= settings.Value.MaxTries;
            _wrong[who] = (count + 1, isLast ? now + settings.Value.TriesTime : until);
            return isLast;
        }
    }

    public void Clear(string who)
    {
        lock (_lock)
        {
            _wrong.Remove(who);
        }
    }
}
