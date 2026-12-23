using System.Text;
using System.Text.RegularExpressions;
using Erp.Kernel.Errors;

namespace Erp.Audit;

/// <summary>
/// A reason is free text, so a person could type a customer's phone number in it. It would then stay in the log for
/// years. The server refuses it and says why (T-14).
/// </summary>
public static partial class ReasonCheck
{
    public static string? Checked(string? reason)
    {
        var text = reason?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        return HasPhone(text) ? throw new DomainException(ErrorCode.PhoneInReason) : text;
    }

    public static bool HasPhone(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var plain = Dates().Replace(WesternDigits(text), " x ");
        return Phone().IsMatch(BetweenDigits().Replace(plain, ""));
    }

    private static string WesternDigits(string text)
    {
        var plain = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            // Arabic digits, Persian digits, and marks that show nothing but can split a number.
            if (c is >= '\u0660' and <= '\u0669')
            {
                plain.Append((char)(c - '\u0660' + '0'));
            }
            else if (c is >= '\u06F0' and <= '\u06F9')
            {
                plain.Append((char)(c - '\u06F0' + '0'));
            }
            else if (char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.Format)
            {
                plain.Append(c);
            }
        }

        return plain.ToString();
    }

    [GeneratedRegex(@"(?<!\d)(?:\d{4}[-/.](?:0?[1-9]|1[0-2])[-/.](?:0?[1-9]|[12]\d|3[01])|(?:0?[1-9]|[12]\d|3[01])[-/.](?:0?[1-9]|1[0-2])[-/.]\d{4})(?!\d)")]
    private static partial Regex Dates();

    [GeneratedRegex(@"(?<=\d)[\s\-.()_]+(?=[\d(])|(?<=\+)\s+(?=\d)")]
    private static partial Regex BetweenDigits();

    // With + or 00: any country. Without: Egypt mobile (also without its zero), a local number that starts with 0,
    // or a Gulf country code.
    [GeneratedRegex(@"(?:\+|(?<!\d)00)\d{8,15}(?!\d)|(?<!\d)(?:20)?0?1[0125]\d{8}(?!\d)|(?<!\d)0[2-9]\d{7,9}(?!\d)|(?<!\d)(?:966|971|965|974|973|968)\d{8,9}(?!\d)")]
    private static partial Regex Phone();
}
