using Erp.Kernel.Errors;

namespace Erp.Access.Contracts;

public static class AccessErrors
{
    /// <summary>One answer for a wrong code, an old one, a used one and an unknown account, so it tells nothing about the account.</summary>
    public static readonly ErrorCode CodeNotRight = new("code_not_right", 410, "الكود مش صح أو انتهى. اتأكد منه أو اطلب كود جديد", "The code is not right or has ended. Check it, or ask for a new one");
}
