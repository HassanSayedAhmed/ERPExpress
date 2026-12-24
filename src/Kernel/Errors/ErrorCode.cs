using Erp.Kernel.Values;

namespace Erp.Kernel.Errors;

/// <summary>
/// A stable code that screens and other systems can rely on. The words can change, the code cannot.
/// A module adds its own codes the same way, in its Contracts project.
/// </summary>
public sealed record ErrorCode(string Code, int Status, string TitleAr, string TitleEn)
{
    public static readonly ErrorCode NotSignedIn = new("not_signed_in", 401, "سجّل دخولك الأول", "Sign in first");
    public static readonly ErrorCode SignInFailed = new("sign_in_failed", 401, "بيانات الدخول مش صح", "The sign-in details are not right");
    public static readonly ErrorCode SecondFactorNeeded = new("second_factor_needed", 401, "كمّل خطوة التأكيد التانية", "Finish the second step of sign-in");
    public static readonly ErrorCode NotAllowed = new("not_allowed", 403, "معندكش صلاحية للخطوة دي", "You do not have permission for this");
    public static readonly ErrorCode CompanyNeeded = new("company_needed", 400, "اختار الشركة الأول", "Choose a company first");

    /// <summary>Also the answer for a record of another company, so nobody can learn that it exists.</summary>
    public static readonly ErrorCode NotFound = new("not_found", 404, "مش لاقيين اللي بتدوّر عليه", "We cannot find this");

    public static readonly ErrorCode NotValid = new("not_valid", 422, "في بيانات محتاجة تتصلّح", "Some of the data needs a correction");
    public static readonly ErrorCode ChangedByOther = new("changed_by_other", 409, "حد تاني عدّل البيانات دي قبلك", "Someone else changed this before you");
    public static readonly ErrorCode PhoneInReason = new("phone_in_reason", 422, "شيل رقم الموبايل من السبب", "Remove the phone number from the reason");
    public static readonly ErrorCode ReasonNeeded = new("reason_needed", 422, "اكتب السبب", "Write the reason");
    public static readonly ErrorCode Expired = new("expired", 410, "اللينك ده انتهى", "This link has ended");
    public static readonly ErrorCode TooManyTries = new("too_many_tries", 429, "محاولات كتير، استنى شوية وجرّب تاني", "Too many tries. Wait a little and try again");
    public static readonly ErrorCode IdempotencyKeyNeeded = new("idempotency_key_needed", 400, "الطلب ناقص مفتاح التكرار", "The request needs an Idempotency-Key");
    public static readonly ErrorCode Unexpected = new("unexpected", 500, "حصلت مشكلة عندنا. جرّب تاني", "Something went wrong on our side. Try again");
}

/// <summary>A refusal that the person can understand and act on. Never put personal data in the detail.</summary>
public sealed class DomainException : Exception
{
    public DomainException(ErrorCode code, string? detail = null, IReadOnlyDictionary<string, string>? fields = null)
        : base(detail ?? code?.TitleEn)
    {
        ArgumentNullException.ThrowIfNull(code);
        Code = code;
        Detail = detail;
        Fields = fields;
    }

    public ErrorCode Code { get; }

    public string? Detail { get; }

    public IReadOnlyDictionary<string, string>? Fields { get; }

    /// <summary>What is wrong with each field, in words. For a rule that a module describes itself.</summary>
    public IReadOnlyDictionary<string, Text2>? FieldTexts { get; init; }

    /// <summary>Who saved first, for <see cref="ErrorCode.ChangedByOther"/>.</summary>
    public long? ChangedByUserId { get; init; }

    public DateTime? ChangedAt { get; init; }
}
