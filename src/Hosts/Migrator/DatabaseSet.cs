using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Erp.Migrator;

/// <summary>
/// The databases of one development machine or one test run: the platform store, the shared company store and one
/// dedicated store. They are apart on purpose, so a mistake that mixes the stores fails at once (T-04).
/// </summary>
public sealed class DatabaseSet
{
    public const string SharedStore = "shared";
    public const string DedicatedStore = "stylecorner";

    /// <summary>Only databases with these names may be deleted.</summary>
    private static readonly string[] Allowed = ["ErpDev", "ErpTest_"];

    private readonly string _server;

    /// <param name="server">A connection of an administrator of a local SQL Server, without a database.</param>
    /// <param name="prefix">The start of the database names.</param>
    public DatabaseSet(string server, string prefix)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        if (!Allowed.Any(a => prefix.StartsWith(a, StringComparison.Ordinal)) || !prefix.All(c => char.IsAsciiLetterOrDigit(c) || c == '_'))
        {
            throw new ArgumentException($"Only databases that start with {string.Join(" or ", Allowed)} can be made again.", nameof(prefix));
        }

        _server = new SqlConnectionStringBuilder(server) { TrustServerCertificate = true }.ConnectionString;
        Prefix = prefix;
    }

    public string Prefix { get; }

    public string AppPassword { get; } = NewPassword();

    public string ReaderPassword { get; } = NewPassword();

    public IReadOnlyDictionary<string, string> CompanyDatabases => new Dictionary<string, string>
    {
        [SharedStore] = $"{Prefix}_Shared",
        [DedicatedStore] = $"{Prefix}_StyleCorner",
    };

    public string PlatformDatabase => $"{Prefix}_Platform";

    public string AppLogin => $"{Prefix}_app";

    public string ReaderLogin => $"{Prefix}_reader";

    /// <summary>The settings that the hosts need for these databases.</summary>
    public IReadOnlyDictionary<string, string?> Settings()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Stores:Platform"] = As(PlatformDatabase, AppLogin, AppPassword),
            ["Migrator:Platform"] = Admin(PlatformDatabase),
        };
        foreach (var (store, database) in CompanyDatabases)
        {
            settings[$"Stores:Company:{store}"] = As(database, AppLogin, AppPassword);
            settings[$"Stores:Reader:{store}"] = As(database, ReaderLogin, ReaderPassword);
            settings[$"Migrator:Company:{store}"] = Admin(database);
        }

        return settings;
    }

    /// <summary>Deletes the databases of this set and makes them again, empty, with the two logins of the app.</summary>
    public async Task RecreateAsync(CancellationToken ct = default)
    {
        await using var admin = await OpenAsync(ct);
        await DropAsync(admin, ct);
        await RunAsync(admin, $"create login [{AppLogin}] with password = '{AppPassword}', check_policy = off", ct);
        await RunAsync(admin, $"create login [{ReaderLogin}] with password = '{ReaderPassword}', check_policy = off", ct);
        foreach (var database in CompanyDatabases.Values.Append(PlatformDatabase))
        {
            await RunAsync(
                admin,
                $"""
                create database [{database}];
                alter database [{database}] set recovery simple, read_committed_snapshot on;
                exec('use [{database}]; create user erp_app for login [{AppLogin}]; create user erp_reader for login [{ReaderLogin}]');
                """,
                ct);
        }
    }

    public async Task DropAsync(CancellationToken ct = default)
    {
        await using var admin = await OpenAsync(ct);
        await DropAsync(admin, ct);
    }

    private async Task DropAsync(SqlConnection admin, CancellationToken ct)
    {
        foreach (var database in CompanyDatabases.Values.Append(PlatformDatabase))
        {
            await RunAsync(admin, $"if db_id('{database}') is not null begin alter database [{database}] set single_user with rollback immediate; drop database [{database}]; end", ct);
        }

        foreach (var login in new[] { AppLogin, ReaderLogin })
        {
            await RunAsync(admin, $"if suser_id('{login}') is not null drop login [{login}]", ct);
        }
    }

    private async Task<SqlConnection> OpenAsync(CancellationToken ct)
    {
        var admin = new SqlConnection(_server);
        await admin.OpenAsync(ct);
        return admin;
    }

    private string Admin(string database) => new SqlConnectionStringBuilder(_server) { InitialCatalog = database }.ConnectionString;

    private string As(string database, string login, string password)
    {
        var user = new SqlConnectionStringBuilder(_server) { InitialCatalog = database, UserID = login, Password = password };
        user.Remove("Integrated Security");
        return user.ConnectionString;
    }

    /// <summary>Letters and digits only, so it is safe inside the SQL text above.</summary>
    private static string NewPassword() => RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789", 32);

    private static async Task RunAsync(SqlConnection connection, string sql, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
#pragma warning disable CA2100 // Names and passwords are checked or made above.
        command.CommandText = sql;
#pragma warning restore CA2100
        await command.ExecuteNonQueryAsync(ct);
    }
}
