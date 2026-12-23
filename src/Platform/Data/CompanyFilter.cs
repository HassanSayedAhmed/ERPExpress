using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Erp.Platform.Data;

/// <summary>
/// The first wall between companies (T-05): every query on a company table gets the company of the call.
/// No code may lift it. An architecture test refuses <c>IgnoreQueryFilters</c> without a list, and any use of this name.
/// The second wall is in <see cref="RowSecurity.CompanyWall"/>.
/// </summary>
internal static class CompanyFilter
{
    public const string Name = "company";

    public static void Apply(ModelBuilder model, CompanyContext context, IMutableEntityType entity)
    {
        var row = Expression.Parameter(entity.ClrType, "row");
        var same = Expression.Equal(
            Expression.Property(row, nameof(ICompanyRow.TenantId)),
            Expression.Property(Expression.Constant(context), nameof(CompanyContext.TenantId)));
        model.Entity(entity.ClrType).HasQueryFilter(Name, Expression.Lambda(same, row));
    }
}
