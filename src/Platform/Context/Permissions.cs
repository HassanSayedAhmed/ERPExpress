using Erp.Kernel.Errors;

namespace Erp.Platform.Context;

/// <summary>
/// "Can" of module-services §1. A permission is a code and an action, such as «config_item.role.publish».
/// The Access module replaces <see cref="PlatformMembersOnly"/> when roles are applied (T078).
/// </summary>
public interface IPermissions
{
    ValueTask<bool> CanAsync(string permission, CancellationToken ct = default);
}

public static class PermissionChecks
{
    public static async Task NeedAsync(this IPermissions permissions, string permission, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(permissions);
        if (!await permissions.CanAsync(permission, ct))
        {
            throw new DomainException(ErrorCode.NotAllowed);
        }
    }
}

/// <summary>Until there are roles, nobody has a permission except the members of the platform's own company, as for /api/admin.</summary>
public sealed class PlatformMembersOnly(CallContext call) : IPermissions
{
    public ValueTask<bool> CanAsync(string permission, CancellationToken ct = default) =>
        ValueTask.FromResult(call is { ActorKind: ActorKind.User, CompanyOrNull.IsPlatform: true });
}
