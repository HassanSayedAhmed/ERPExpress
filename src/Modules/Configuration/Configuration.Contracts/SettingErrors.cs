using Erp.Kernel.Errors;

namespace Erp.Configuration.Contracts;

/// <summary>The codes of settings-api.yaml, and of the access check in settings-resolution §4.</summary>
public static class SettingErrors
{
    public static readonly ErrorCode FeatureUnavailable = new("feature_unavailable", 404, "الخدمة دي مش متاحة في حسابك", "This service is not available in your account");
    public static readonly ErrorCode FeatureLocked = new("feature_locked", 403, "الخدمة دي مقفولة في حسابك. تقدر تطلبها", "This service is locked in your account. You can ask for it");
    public static readonly ErrorCode FeatureReadOnly = new("feature_read_only", 409, "الخدمة دي للقراية بس دلوقتي", "This service is read only now");

    public static readonly ErrorCode ValueOutOfRange = new("value_out_of_range", 422, "القيمة برّه الحدود المسموحة", "The value is outside the allowed range");
    public static readonly ErrorCode LevelNotAllowed = new("level_not_allowed", 422, "الإعداد ده مايتغيّرش من هنا", "This setting cannot be set at this level");
    public static readonly ErrorCode LevelLocked = new("level_locked", 409, "الإعداد ده مقفول من مستوى أعلى", "This setting is locked at a higher level");
    public static readonly ErrorCode NotAllowedToChange = new("not_allowed_to_change", 403, "الإعداد ده بيتحكم فيه مدير المنصة", "The platform admin controls this setting");
    public static readonly ErrorCode RuleBroken = new("rule_broken", 422, "التغيير ده بيتعارض مع إعداد تاني", "This change does not fit with another setting");
    public static readonly ErrorCode ItemIncomplete = new("item_incomplete", 422, "كمّل بيانات الاختيار الأول", "Complete the item first");
    public static readonly ErrorCode LastActiveItem = new("last_active_item", 422, "لازم يفضل اختيار واحد شغال على الأقل", "At least one item must stay on");
    public static readonly ErrorCode NeedsOtherFeature = new("needs_other_feature", 422, "الخدمة دي محتاجة خدمة تانية تكون شغالة", "This service needs another one to be on");
    public static readonly ErrorCode LegalReviewMissing = new("legal_review_missing", 422, "المراجعة القانونية للسوق لسه ما خلصتش", "The legal review of the market is not done yet");
    public static readonly ErrorCode StalePreview = new("stale_preview", 409, "حد تاني غيّر الإعداد ده. راجع التأثير تاني", "Someone else changed this setting. Look at the effect again");
    public static readonly ErrorCode AlreadyStarted = new("already_started", 409, "التغيير ده بدأ خلاص", "This change has started already");

    public static readonly ErrorCode PlannedChangeFirst = new("planned_change_first", 409, "في تغيير متحدد هنا لميعاد جاي. الغيه الأول", "A change is planned here for a later date. Cancel it first");

    /// <summary>A module did not say in time what the change does. Its silence is never read as "no effect".</summary>
    public static readonly ErrorCode EffectNotReady = new("effect_not_ready", 503, "لسه بنحسب التأثير. جرّب تاني بعد شوية", "The effect is not ready yet. Try again in a moment");
}
