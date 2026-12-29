using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.Tenancy.Data;
using Hangfire.SqlServer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Migrator;

/// <summary>
/// Brings every database to the newest form, one after the other. It stops at the first fault and says where,
/// so the next ones keep working on the old form. It is safe to run again.
/// </summary>
public sealed class DatabaseUpdater(IServiceCollection services, IConfiguration configuration, TextWriter output)
{
    /// <summary>The same name as in the worker.</summary>
    private const string JobSchema = "job";

    private readonly List<StoreContextType> _contexts = [.. services.Select(s => s.ImplementationInstance).OfType<StoreContextType>()];

    public async Task UpdateAllAsync(CancellationToken ct = default)
    {
        var platform = configuration["Migrator:Platform"] ?? throw new InvalidOperationException("Set Migrator:Platform, a connection that may change the database.");
        await UpdateAsync("platform", platform, isCompany: false, ct);
        foreach (var store in configuration.GetSection("Migrator:Company").GetChildren())
        {
            await NoteStateAsync(platform, store.Key, DataStoreState.Updating, ct);
            try
            {
                var version = await UpdateAsync(store.Key, store.Value!, isCompany: true, ct);
                await NoteVersionAsync(platform, store.Key, version, ct);
            }
            catch (InvalidOperationException)
            {
                await NoteStateAsync(platform, store.Key, DataStoreState.Failed, ct);
                throw;
            }

            await NoteStateAsync(platform, store.Key, DataStoreState.Active, ct);
        }
    }

    private async Task<string> UpdateAsync(string name, string connection, bool isCompany, CancellationToken ct)
    {
        await output.WriteLineAsync($"{name}: updating");
        var contexts = _contexts.Where(c => c.IsCompany == isCompany).Select(c => StoreRegistration.ForMigration(c.Type, connection)).ToList();
        try
        {
            var newest = "";
            foreach (var context in contexts)
            {
                await context.Database.MigrateAsync(ct);
                var last = (await context.Database.GetAppliedMigrationsAsync(ct)).LastOrDefault() ?? "";
                newest = string.CompareOrdinal(last, newest) > 0 ? last : newest;
            }

            await using var admin = new SqlConnection(connection);
            await admin.OpenAsync(ct);
            await CompanyWall.BuildAsync(admin, contexts, isCompany, ct);
            if (isCompany && await CompanyWall.OpenTablesAsync(admin, ct) is { Count: > 0 } open)
            {
                throw new InvalidOperationException($"No wall between companies on: {string.Join(", ", open)} (T-05).");
            }

            if (!isCompany)
            {
                SqlServerObjectsInstaller.Install(admin, JobSchema, enableHeavyMigrations: true);
            }

            await GiveRightsAsync(admin, isCompany, ct);
            await output.WriteLineAsync($"{name}: done, {newest}");
            return newest;
        }
        catch (Exception e) when (e is SqlException or InvalidOperationException)
        {
            throw new InvalidOperationException($"{name}: stopped. {e.Message} The databases after it were not touched.", e);
        }
        finally
        {
            foreach (var context in contexts)
            {
                await context.DisposeAsync();
            }
        }
    }

    /// <summary>The two users exist already: the server's administrator makes them (deploy/database).</summary>
    private static async Task GiveRightsAsync(SqlConnection admin, bool isCompany, CancellationToken ct)
    {
        await using var command = admin.CreateCommand();
        command.CommandText = isCompany
            ? $"""
              alter role {CompanyWall.AppRole} add member erp_app; grant select on schema::evt to {CompanyWall.ReaderUser};
              grant select on cfg.ConfigVersion to {CompanyWall.ReaderUser}; grant select on cfg.SettingValue to {CompanyWall.ReaderUser};
              grant select on cfg.OptionItem to {CompanyWall.ReaderUser}; grant select on cfg.OptionState to {CompanyWall.ReaderUser};
              """
            : $"alter role {CompanyWall.AppRole} add member erp_app; grant select, insert, update, delete, execute on schema::{JobSchema} to {CompanyWall.AppRole};";
        await command.ExecuteNonQueryAsync(ct);
    }

    private static Task NoteVersionAsync(string platform, string store, string version, CancellationToken ct) => NoteAsync(
        platform, "update t set SchemaVersion = @value from plat.Tenant t join plat.DataStore s on s.Id = t.DataStoreId where s.Name = @store", store, version, ct);

    /// <summary>A new store has no line yet. It gets one, already active, when it is added.</summary>
    private static Task NoteStateAsync(string platform, string store, DataStoreState state, CancellationToken ct) => NoteAsync(
        platform, "update plat.DataStore set State = @value where Name = @store", store, state.ToString(), ct);

    private static async Task NoteAsync(string platform, string sql, string store, string value, CancellationToken ct)
    {
        await using var admin = new SqlConnection(platform);
        await admin.OpenAsync(ct);
        await using var command = admin.CreateCommand();
#pragma warning disable CA2100 // The two texts above.
        command.CommandText = sql;
#pragma warning restore CA2100
        command.Parameters.AddWithValue("@value", value);
        command.Parameters.AddWithValue("@store", store);
        await command.ExecuteNonQueryAsync(ct);
    }
}
