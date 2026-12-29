using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Values;

namespace Erp.Configuration.Changes.Rules;

/// <summary>
/// Keys of settings that a rule reads and that another build step loads. Until then the rule leaves them out (T218).
/// The architecture tests keep the list of them: tests/ArchitectureTests/settings-not-loaded-yet.txt.
/// </summary>
internal static class RuleKeys
{
    /// <summary>ST-016.</summary>
    public static readonly SettingKey<bool> WhatsApp = new("confirmation.whatsapp");

    /// <summary>ST-022.</summary>
    public static readonly SettingKey<bool> ByHand = new("confirmation.by_hand");

    /// <summary>ST-009.</summary>
    public static readonly SettingKey<string> DataMode = new("customer_data.mode");

    /// <summary>ST-010.</summary>
    public static readonly SettingKey<string[]> OpenFields = new("customer_data.open_fields");

    /// <summary>ST-011.</summary>
    public static readonly SettingKey<bool> LegalReview = new("customer_data.legal_review");

    public const string Hidden = "hidden";
    public const string Partial = "partial";
    public const string Phone = "phone";
}

/// <summary>R-01: with WhatsApp confirmation off, somebody must be able to call the customer and confirm by hand. Else no order moves.</summary>
public sealed class SomebodyCanConfirm : ISettingRule
{
    private static readonly Text2 NoHand = new(
        "تأكيد واتساب مقفول، والتأكيد اليدوي كمان مقفول، فمفيش طلب هيتأكد", "WhatsApp confirmation and confirmation by hand are both off, so no order can be confirmed");

    private static readonly Text2 OpenHand = new("شغّل التأكيد اليدوي الأول، أو سيب تأكيد واتساب شغال", "Turn on confirmation by hand first, or leave WhatsApp confirmation on");

    private static readonly Text2 NoPhone = new(
        "تأكيد واتساب مقفول، ورقم العميل مخفي، فمحدش هيقدر يتصل ويأكد", "WhatsApp confirmation is off and the phone is hidden, so nobody can call and confirm");

    private static readonly Text2 OpenPhone = new("اظهر رقم الموبايل الأول، أو سيب تأكيد واتساب شغال", "Show the phone first, or leave WhatsApp confirmation on");

    public string Code => "R-01";

    public IEnumerable<BrokenRule> Check(RuleQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);
        var after = question.After;
        string[] keys = [RuleKeys.WhatsApp.Key, RuleKeys.ByHand.Key, RuleKeys.DataMode.Key, RuleKeys.OpenFields.Key];
        if (!question.Changed.Overlaps(keys) || !after.Has(RuleKeys.WhatsApp.Key) || after.Get(RuleKeys.WhatsApp))
        {
            yield break;
        }

        if (after.Has(RuleKeys.ByHand.Key) && !after.Get(RuleKeys.ByHand))
        {
            yield return new BrokenRule(SettingErrors.RuleBroken, NoHand, OpenHand);
        }

        if (after.Has(RuleKeys.DataMode.Key) && IsPhoneHidden(after))
        {
            yield return new BrokenRule(SettingErrors.RuleBroken, NoPhone, OpenPhone);
        }
    }

    private static bool IsPhoneHidden(ISettingsView view) => view.Get(RuleKeys.DataMode) switch
    {
        RuleKeys.Hidden => true,
        RuleKeys.Partial => !view.Has(RuleKeys.OpenFields.Key) || !view.Get(RuleKeys.OpenFields).Contains(RuleKeys.Phone),
        _ => false,
    };
}

/// <summary>R-02: customer data shows before the confirmation only in a market whose legal review is done (FR-078).</summary>
public sealed class LegalReviewFirst : ISettingRule
{
    private static readonly Text2 Message = new("بيانات العميل ماتظهرش قبل المراجعة القانونية للسوق", "Customer data cannot show before the legal review of the market");
    private static readonly Text2 HowToFix = new("خلّص المراجعة القانونية وسجّلها في إعدادات السوق", "Finish the legal review and record it in the settings of the market");

    public string Code => "R-02";

    public IEnumerable<BrokenRule> Check(RuleQuestion question)
    {
        ArgumentNullException.ThrowIfNull(question);
        var after = question.After;
        if (question.Changed.Overlaps([RuleKeys.DataMode.Key, RuleKeys.LegalReview.Key]) && after.Has(RuleKeys.DataMode.Key) && after.Get(RuleKeys.DataMode) != RuleKeys.Hidden
            // Without the setting there was no review. This rule is about the law, so it does not wait for the setting.
            && !(after.Has(RuleKeys.LegalReview.Key) && after.Get(RuleKeys.LegalReview)))
        {
            yield return new BrokenRule(SettingErrors.LegalReviewMissing, Message, HowToFix);
        }
    }
}
