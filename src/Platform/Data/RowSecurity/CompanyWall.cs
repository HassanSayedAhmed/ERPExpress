using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Erp.Platform.Data.RowSecurity;

/// <summary>A row that is written once. The app's database user cannot change it or delete it (T-13).</summary>
public interface IWrittenOnce;

/// <summary>A row that is never changed, and is deleted only together with personal data.</summary>
public interface INeverChanged;

/// <summary>
/// The second wall between companies (T-05), inside the database. Every company table gets a security policy that
/// compares the row with the company id of the connection. It also covers SQL written by hand, and it refuses writes.
/// It runs after each update and is safe to repeat.
/// </summary>
public static class CompanyWall
{
    public const string AppRole = "erp_app_role";
    public const string ReaderUser = "erp_reader";

    private const string Setup = $"""
        if schema_id('sec') is null exec('create schema sec');
        if database_principal_id('{AppRole}') is null create role {AppRole};
        if object_id('sec.OwnCompany') is null exec('
            create function sec.OwnCompany(@TenantId int) returns table with schemabinding as
            return select 1 as Own
            where @TenantId = cast(session_context(N''TenantId'') as int) or user_name() = N''{ReaderUser}''');
        """;

    // @table is [schema].[table] from the model, not from a person.
    private const string Protect = """
        declare @policy sysname = replace(translate(@table, '[].', '   '), ' ', ''), @sql nvarchar(max);
        if not exists (select 1 from sys.security_predicates where target_object_id = object_id(@table))
        begin
            set @sql = concat(
                'create security policy sec.', quotename(@policy),
                ' add filter predicate sec.OwnCompany(TenantId) on ', @table,
                ', add block predicate sec.OwnCompany(TenantId) on ', @table,
                ' with (state = on, schemabinding = on)');
            exec (@sql);
        end
        """;

    /// <summary>Gives the app its rights table by table, and puts the wall on every company table.</summary>
    public static async Task BuildAsync(SqlConnection admin, IReadOnlyList<StoreContext> contexts, bool isCompany, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(contexts);
        await RunAsync(admin, Setup, null, ct);
        foreach (var numbers in contexts.SelectMany(c => c.Model.GetSequences()))
        {
            await RunAsync(admin, $"grant update on [{numbers.Schema}].[{numbers.Name}] to {AppRole}", null, ct);
        }

        foreach (var entity in contexts.SelectMany(c => c.Model.GetEntityTypes()))
        {
            var table = $"[{entity.GetSchema()}].[{entity.GetTableName()}]";
            await RunAsync(admin, $"grant select, insert, update, delete on {table} to {AppRole}", null, ct);
            if (entity.ClrType.IsAssignableTo(typeof(IWrittenOnce)))
            {
                await RunAsync(admin, $"deny update, delete on {table} to {AppRole}", null, ct);
            }
            else if (entity.ClrType.IsAssignableTo(typeof(INeverChanged)))
            {
                await RunAsync(admin, $"deny update on {table} to {AppRole}", null, ct);
            }

            if (isCompany)
            {
                await RunAsync(admin, Protect, table, ct);
            }
        }
    }

    /// <summary>Tables with a company column and no policy. It must be empty; the migrator and a test check it.</summary>
    public static async Task<IReadOnlyList<string>> OpenTablesAsync(SqlConnection connection, CancellationToken ct = default)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = """
            select concat(schema_name(t.schema_id), '.', t.name) from sys.tables t
            join sys.columns c on c.object_id = t.object_id and c.name = 'TenantId'
            where not exists (
                select 1 from sys.security_predicates p join sys.security_policies s on s.object_id = p.object_id
                where p.target_object_id = t.object_id and s.is_enabled = 1
                group by p.target_object_id having count(distinct p.predicate_type) = 2)
            """;
        var open = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            open.Add(reader.GetString(0));
        }

        return open;
    }

    private static async Task RunAsync(SqlConnection admin, string sql, string? table, CancellationToken ct)
    {
        await using var command = admin.CreateCommand();
#pragma warning disable CA2100 // Table names come from the model of the code.
        command.CommandText = sql;
#pragma warning restore CA2100
        if (table is not null)
        {
            command.Parameters.AddWithValue("@table", table);
        }

        await command.ExecuteNonQueryAsync(ct);
    }
}
