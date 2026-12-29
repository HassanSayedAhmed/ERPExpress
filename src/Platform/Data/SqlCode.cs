using System.Data;
using Microsoft.Data.SqlClient;

namespace Erp.Platform.Data;

/// <summary>
/// A key or a code in SQL written by hand. These columns are varchar, and EF sends a plain string as nvarchar. SQL Server then
/// cannot go straight to one row: a lock on one row becomes a lock on all of them, and two calls can stop each other (error 1205).
/// </summary>
public static class SqlCode
{
    /// <summary>For the value of a query by hand: <c>where [Key] = {SqlCode.Of(key)}</c>.</summary>
    public static SqlParameter Of(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        // One size for all, so that SQL Server keeps one plan and not one for each length.
        return new SqlParameter { SqlDbType = SqlDbType.VarChar, Size = 8000, Value = value };
    }
}
