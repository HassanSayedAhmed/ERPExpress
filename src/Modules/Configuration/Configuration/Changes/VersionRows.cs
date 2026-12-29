using Erp.Configuration.Changes.Data;
using Erp.Platform.Data;
using Microsoft.EntityFrameworkCore;

namespace Erp.Configuration.Changes;

/// <summary>
/// The row with the number of a store's settings (C-08). A change takes it before anything else and keeps it until its end,
/// so two changes of the same settings never overlap, and a server that asks for the number waits for the change.
/// </summary>
internal static class VersionRows
{
    public static async Task<PlatformConfigVersion> LockAsync(DbSet<PlatformConfigVersion> rows, CancellationToken ct)
    {
        const string scope = PlatformConfigVersion.OnlyScope;
        if (await rows.FromSql($"select * from plat.ConfigVersion with (updlock, holdlock) where Scope = {SqlCode.Of(scope)}").SingleOrDefaultAsync(ct) is { } row)
        {
            return row;
        }

        return rows.Add(new PlatformConfigVersion { Scope = scope }).Entity;
    }

    public static async Task<CompanyConfigVersion> LockAsync(DbSet<CompanyConfigVersion> rows, CancellationToken ct)
    {
        const string scope = CompanyConfigVersion.OnlyScope;
        if (await rows.FromSql($"select * from cfg.ConfigVersion with (updlock, holdlock) where Scope = {SqlCode.Of(scope)}").SingleOrDefaultAsync(ct) is { } row)
        {
            return row;
        }

        return rows.Add(new CompanyConfigVersion { Scope = scope }).Entity;
    }
}
