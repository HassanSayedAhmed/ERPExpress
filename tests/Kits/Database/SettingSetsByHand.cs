using Erp.Configuration.Data;
using Erp.Configuration.SettingSets.Data;
using Erp.Kernel.Ids;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.TestKits;

/// <summary>
/// Contract profiles and business types for a test. The screens that make them come later (010 T244 and T276), so the rows are
/// written here as those tasks will write them. Remove this then.
/// </summary>
public static class SettingSetsByHand
{
    /// <param name="scope">A scope that is inside the platform's own company.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="kind">Contract or business type.</param>
    /// <param name="key">The setting.</param>
    /// <param name="value">JSON. Null: the set says nothing about it.</param>
    /// <param name="isLocked">The company only reads it.</param>
    /// <param name="from">When the company goes on the set.</param>
    public static async Task PutOnAsync(this IServiceProvider scope, int tenantId, SetKind kind, string key, string? value, bool isLocked, DateTime from)
    {
        var store = scope.GetRequiredService<PlatformSettingsContext>();
        var ids = scope.GetRequiredService<IRecordIdMaker>();
        var isProfile = kind == SetKind.Profile;
        var set = new SettingSet { Id = ids.Next(), Kind = kind, NameAr = isProfile ? "توزيع وجملة" : "شركة شحن", NameEn = isProfile ? "Wholesale" : "Courier" };
        var version = new SettingSetVersion { Id = ids.Next(), SetId = set.Id, VersionNo = 1, Status = SetVersionStatus.Published, PublishedAt = from };
        store.AddRange(set, version);
        if (value is not null)
        {
            store.Add(new SettingSetValue { VersionId = version.Id, Key = key, Value = value, IsLocked = isLocked });
        }

        store.Add(new TenantSettingSet { Id = ids.Next(), TenantId = tenantId, Kind = kind, VersionId = version.Id, EffectiveFrom = from, ChangeId = ids.Next() });
        await store.SaveChangesAsync();
    }
}
