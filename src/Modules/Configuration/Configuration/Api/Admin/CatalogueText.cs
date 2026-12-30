using System.Collections.Frozen;
using System.Globalization;
using System.Text;
using Erp.Kernel.Values;

namespace Erp.Configuration.Api.Admin;

/// <summary>A rule with no switch (FR-080). It is shown with a lock and one line of explanation.</summary>
public sealed record FixedRule(string Key, Text2 Name, Text2 Effect);

/// <summary>The words of settings-catalog.md that are not in a manifest: the groups in their order, and the four fixed rules.</summary>
public static class CatalogueText
{
    /// <summary>A manifest gives the Arabic name of a group. A group that is not here comes last, with the name as it is.</summary>
    private static readonly Text2[] Groups =
    [
        new("الخدمات والمميزات", "Modules and features"), new("بيانات العملاء", "Customer data"), new("تأكيد الطلبات", "Order confirmation"),
        new("الرسوم والمحفظة", "Fees and wallet"), new("المتجر", "Store"), new("التوصيل والدفع عند الباب", "Delivery and payment at the door"),
        new("المبيعات والمناديب", "Sales and agents"), new("المخزون والمشتريات", "Stock and purchasing"), new("الحسابات والفواتير", "Accounting and invoices"),
        new("الفريق والموافقات", "Team and approvals"), new("الرسايل والتقارير والربط", "Messages, reports and connections"),
        new("السوق والنشاط والكلام", "Market, business type and words"),
    ];

    private static readonly FrozenDictionary<string, int> Order = Groups.Select((g, i) => (g.Ar, i)).ToFrozenDictionary(g => g.Ar, g => g.i);

    public static IReadOnlyList<FixedRule> FixedRules { get; } =
    [
        new("fixed.order_fee_once", new("رسوم الطلب مرة واحدة للطلب المؤكد", "One order fee for each confirmed order"),
            new("تقدر تغيّر الشرايح والمبالغ والتواريخ، لكل سوق وتعاقد.", "You can change the tiers, the amounts and the dates, for each market and contract.")),
        new("fixed.balanced_entries", new("القيود متوازنة ومش بتتمسح", "Accounting entries are balanced and never deleted"),
            new("تقدر تغيّر دليل الحسابات وقواعد القيود والفترات.", "You can change the accounts, the posting rules and the periods.")),
        new("fixed.audit_log", new("سجل العمليات شغال دايمًا", "The audit log is always on"),
            new("تقدر تغيّر مدة الحفظ ومين يشوفه.", "You can change how long it is kept and who sees it.")),
        new("fixed.no_client_code", new("أي تخصيص لعميل بالإعدادات، مش بكود خاص بيه", "Clients are customised by settings, not by code of their own"),
            new("لو ناقصك إعداد، بنضيفه لكل الشركات.", "If a setting is missing, we add it for every company.")),
    ];

    public static int OrderOf(string group) => Order.GetValueOrDefault(group, Groups.Length);

    public static Text2 NameOf(string group) => Order.TryGetValue(group, out var i) ? Groups[i] : new(group, group);

    /// <summary>
    /// One way of writing for a search: no marks above the letters, one form of each letter that people mix up, and digits as 0–9.
    /// </summary>
    public static string Fold(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var folded = new StringBuilder(text.Length);
        foreach (var letter in text)
        {
            if (letter == 'ـ' || CharUnicodeInfo.GetUnicodeCategory(letter) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            folded.Append(letter switch
            {
                'أ' or 'إ' or 'آ' or 'ٱ' => 'ا',
                'ى' or 'ئ' => 'ي',
                'ؤ' => 'و',
                'ة' => 'ه',
                _ => char.IsDigit(letter) ? (char)('0' + CharUnicodeInfo.GetDecimalDigitValue(letter)) : char.ToLowerInvariant(letter),
            });
        }

        return folded.ToString();
    }
}
