using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Time;
using Erp.Platform.Context;

namespace Erp.Configuration.Access;

/// <summary>When the person of this call opened the form that they save now. Only the gate sets it, from a signed time.</summary>
public sealed class OpenForm
{
    public DateTime? OpenedAt { get; set; }
}

/// <summary>The seven lines of settings-resolution §4. The first four say what the company has. The role can only make it less.</summary>
public sealed class FeatureAccess(
    SettingsCache cache, CallContext call, ICompanyDirectory companies, IServicePayments payments, IRoleReach roles, OpenForm form, IClock clock) : IFeatureAccess
{
    private bool? _isAccountClosed;

    public async ValueTask<AccessAnswer> FindAsync(string feature, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(feature);
        var ofCompany = await OfCompanyAsync(feature, ct);
        if (!ofCompany.CanRead)
        {
            return ofCompany;
        }

        return await roles.FindAsync(feature, ct) switch
        {
            RoleReach.Nothing => new AccessAnswer(FeatureState.Hidden, AccessReason.RoleRefuses),
            RoleReach.ViewOnly when ofCompany.CanWrite => new AccessAnswer(FeatureState.ReadOnly, AccessReason.RoleViewsOnly),
            _ => ofCompany,
        };
    }

    public async ValueTask NeedAsync(string feature, bool toWrite, CancellationToken ct = default)
    {
        var answer = await FindAsync(feature, ct);
        var refusal = answer.State switch
        {
            FeatureState.Hidden => SettingErrors.FeatureUnavailable,
            FeatureState.ShownLocked => SettingErrors.FeatureLocked,
            FeatureState.ReadOnly when toWrite => SettingErrors.FeatureReadOnly,
            _ => null,
        };
        if (refusal is not null)
        {
            throw new DomainException(refusal);
        }
    }

    private async ValueTask<AccessAnswer> OfCompanyAsync(string feature, CancellationToken ct)
    {
        var tenant = call.Company.TenantId;
        var snapshot = await cache.GetAsync(tenant, ct);
        if (!FeatureTree.IsOn(snapshot.Platform, feature, key => snapshot.Find(key, SettingPlace.Platform).Value) && !IsLateSave(snapshot, feature))
        {
            var style = SettingJson.Read<ClosedStyle>(snapshot.Find(ConfigurationSettings.ClosedStyle.Key, SettingPlace.Platform).Value);
            return new AccessAnswer(style == ClosedStyle.ShownLocked ? FeatureState.ShownLocked : FeatureState.Hidden, AccessReason.FeatureOff);
        }

        _isAccountClosed ??= (await companies.FindManyAsync([tenant], ct)).Single().IsClosed;
        return _isAccountClosed.Value ? new AccessAnswer(FeatureState.ReadOnly, AccessReason.AccountClosed)
            : await payments.IsUnpaidAsync(snapshot.Platform.Features[feature].Module, ct) ? new AccessAnswer(FeatureState.ReadOnly, AccessReason.ServiceUnpaid)
            : AccessAnswer.Open;
    }

    /// <summary>The form was opened while the feature was open, and ST-140 has not ended since the feature closed.</summary>
    private bool IsLateSave(SettingsSnapshot snapshot, string feature)
    {
        if (form.OpenedAt is not { } openedAt || !IsOnAt(snapshot, feature, openedAt))
        {
            return false;
        }

        var closedAt = SettingsSnapshot.Starts(snapshot.Platform, snapshot.Company, snapshot.Facts)
            .Where(s => s > openedAt && s <= snapshot.StartedAt).Order().First(s => !IsOnAt(snapshot, feature, s));
        var minutes = SettingJson.Read<Limit>(snapshot.Find(ConfigurationSettings.LateSaveMinutes.Key, SettingPlace.Platform).Value);
        return minutes.IsUnlimited || clock.UtcNow <= closedAt.AddMinutes((double)minutes.Most!.Value);
    }

    private static bool IsOnAt(SettingsSnapshot snapshot, string feature, DateTime at) =>
        FeatureTree.IsOn(snapshot.Platform, feature, key => snapshot.FindAt(key, SettingPlace.Platform, at).Value);
}

/// <summary>Until the Access module applies roles (002 T078), a role allows everything that the company has.</summary>
internal sealed class EveryRoleFull : IRoleReach
{
    public ValueTask<RoleReach> FindAsync(string feature, CancellationToken ct = default) => ValueTask.FromResult(RoleReach.Full);
}

/// <summary>Until the Wallet module charges for services, every one is paid.</summary>
internal sealed class EveryServicePaid : IServicePayments
{
    public ValueTask<bool> IsUnpaidAsync(string module, CancellationToken ct = default) => ValueTask.FromResult(false);
}
