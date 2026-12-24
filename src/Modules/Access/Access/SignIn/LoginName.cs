namespace Erp.Access.SignIn;

/// <summary>What a person types to sign in: an email or a phone number, in one form.</summary>
public static class LoginName
{
    /// <param name="homeCode">The country code for a number that starts with 0.</param>
    public static string Clean(string typed, string homeCode)
    {
        ArgumentNullException.ThrowIfNull(typed);
        var text = typed.Trim();
        return text.Contains('@', StringComparison.Ordinal) ? Email(text) : Phone(text, homeCode);
    }

#pragma warning disable CA1308 // An email is shown in small letters.
    public static string Email(string typed) => typed?.Trim().ToLowerInvariant() ?? "";
#pragma warning restore CA1308

    /// <summary>Only the digits, also when they are typed as ٠١٢.</summary>
    public static string Digits(string typed) =>
        string.Concat((typed ?? "").Where(char.IsDigit).Select(c => (char)('0' + (int)char.GetNumericValue(c))));

    public static string Phone(string typed, string homeCode)
    {
        var digits = Digits(typed);
        return digits.StartsWith("00", StringComparison.Ordinal) ? digits[2..]
            : digits.StartsWith('0') ? homeCode + digits[1..]
            : digits;
    }
}
