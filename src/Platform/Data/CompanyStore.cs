using Erp.Platform.Context;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Erp.Platform.Data;

/// <summary>
/// Everything that belongs to one company, in the shared database or in its own.
/// The company id goes on the connection as read only, so the database refuses the rows of any other company.
/// </summary>
public sealed class CompanyStore(CallContext call, IOptions<StoreSettings> settings, StoreGuard guard) : StoreSession(guard)
{
    public int TenantId => call.Company.TenantId;

    protected override string ConnectionString => settings.Value.CompanyStore(call.Company.StoreName);

    protected override string Name => "company";

    protected override async Task PrepareAsync(SqlConnection connection, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "exec sys.sp_set_session_context @key = N'TenantId', @value = @tenant, @read_only = 1";
        command.Parameters.AddWithValue("@tenant", TenantId);
        await command.ExecuteNonQueryAsync(ct);
    }
}
