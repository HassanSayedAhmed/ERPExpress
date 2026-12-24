using Erp.Access.Data.Platform;
using Erp.Kernel.Errors;
using Microsoft.AspNetCore.Identity;

namespace Erp.Access.SignIn;

internal static class Passwords
{
    /// <summary>Checked when there is no such person, so that the answer takes the same time.</summary>
    public static readonly string NobodyHash = new PasswordHasher<User>().HashPassword(null!, Keys.New());

    /// <summary>The rules for a new password.</summary>
    public static void Check(string password, SignInSettings settings)
    {
        if (password.Length < settings.MinPasswordLength)
        {
            throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { ["password"] = $"min_length:{settings.MinPasswordLength}" });
        }
    }
}
