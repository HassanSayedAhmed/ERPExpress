using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Erp.Access.SignIn;

/// <summary>The six digits of an authenticator app (RFC 6238: SHA-1, 30 seconds).</summary>
public static class OneTimeCode
{
    private const int Seconds = 30;
    private const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    public static byte[] NewSecret() => RandomNumberGenerator.GetBytes(20);

    /// <summary>The step of a code that is right, or null. A code of the step before or after is accepted, for a clock that is a little wrong.</summary>
    public static long? Find(byte[] secret, string typed, DateTime now, long lastUsedStep)
    {
        ArgumentNullException.ThrowIfNull(typed);
        var code = string.Concat(typed.Where(char.IsDigit).Select(c => (char)('0' + (int)char.GetNumericValue(c))));
        var current = Step(now);
        long? found = null;
        for (var step = current - 1; step <= current + 1; step++)
        {
            var same = CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(At(secret, step)), Encoding.ASCII.GetBytes(code));
            if (same && step > lastUsedStep)
            {
                found = step;
            }
        }

        return found;
    }

    public static string At(byte[] secret, DateTime now) => At(secret, Step(now));

    /// <summary>The form that a person can type in the app by hand.</summary>
    public static string Text(byte[] secret)
    {
        ArgumentNullException.ThrowIfNull(secret);
        var text = new StringBuilder();
        var (bits, count) = (0, 0);
        foreach (var b in secret)
        {
            bits = (bits << 8) | b;
            count += 8;
            while (count >= 5)
            {
                count -= 5;
                text.Append(Letters[(bits >> count) & 31]);
            }
        }

        return count > 0 ? text.Append(Letters[(bits << (5 - count)) & 31]).ToString() : text.ToString();
    }

    /// <summary>The secret from the text of <see cref="Text"/>.</summary>
    public static byte[] Bytes(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var bytes = new List<byte>();
        var (bits, count) = (0, 0);
        foreach (var letter in text)
        {
            bits = ((bits << 5) | Letters.IndexOf(letter, StringComparison.Ordinal)) & 0xFFFF;
            count += 5;
            if (count >= 8)
            {
                count -= 8;
                bytes.Add((byte)(bits >> count));
            }
        }

        return [.. bytes];
    }

    private static long Step(DateTime now) => new DateTimeOffset(now).ToUnixTimeSeconds() / Seconds;

    private static string At(byte[] secret, long step)
    {
        Span<byte> counter = stackalloc byte[8];
        BinaryPrimitives.WriteInt64BigEndian(counter, step);
        Span<byte> hash = stackalloc byte[20];
#pragma warning disable CA5350 // The standard says SHA-1, and authenticator apps expect it.
        HMACSHA1.HashData(secret, counter, hash);
#pragma warning restore CA5350
        var number = BinaryPrimitives.ReadInt32BigEndian(hash[(hash[^1] & 15)..]) & 0x7FFFFFFF;
        return (number % 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
    }
}
