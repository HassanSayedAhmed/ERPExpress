using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Erp.Platform.Data;

/// <summary>data-model.md "Rules for every table", 1 to 11, said once for every module.</summary>
internal static class TableConventions
{
    private const int DefaultTextLength = 200;

    public static void ConfigureTypes(ModelConfigurationBuilder types)
    {
        types.Properties<RecordId>().HaveConversion<RecordIdConverter>();
        types.Properties<DateTime>().HaveConversion<UtcConverter>().HaveColumnType("datetime2(3)");
        types.Properties<decimal>().HavePrecision(19, Money.Decimals);
        types.Properties<Enum>().HaveConversion<string>().HaveMaxLength(40).AreUnicode(false);
        types.Properties<string>().HaveMaxLength(DefaultTextLength);
    }

    public static void Apply(ModelBuilder model, StoreContext context)
    {
        foreach (var entity in model.Model.GetEntityTypes().ToList())
        {
            var type = entity.ClrType;
            var isCompanyRow = type.IsAssignableTo(typeof(ICompanyRow));
            if (isCompanyRow != context is CompanyContext)
            {
                throw new InvalidOperationException($"{type.Name} is in the wrong store (T-04).");
            }

            foreach (var property in entity.GetProperties().Where(p => p.ClrType == typeof(RecordId)))
            {
                // The app makes every id (T-06).
                property.ValueGenerated = ValueGenerated.Never;
            }

            if (type.IsAssignableTo(typeof(Row)))
            {
                model.Entity(type).Property(nameof(Row.RowVersion)).IsRowVersion();
            }

            if (type.IsAssignableTo(typeof(IHasCustomFields)))
            {
                model.Entity(type).Property(nameof(IHasCustomFields.Custom)).HasColumnType("json");
            }

            foreach (var json in entity.GetProperties().Where(p => p.GetColumnType() == "json"))
            {
                // The general text length does not fit this type.
                json.SetMaxLength(null);
            }

            foreach (var link in entity.GetForeignKeys())
            {
                // Used records are archived, not deleted (rule 7).
                link.DeleteBehavior = DeleteBehavior.Restrict;
            }

            if (isCompanyRow)
            {
                CompanyFirst(entity);
                CompanyFilter.Apply(model, (CompanyContext)context, entity);
            }
        }
    }

    /// <summary>Rule 1: the company comes first in the key and in each index. A module that forgets it does not start.</summary>
    private static void CompanyFirst(IMutableEntityType entity)
    {
        entity.FindProperty(nameof(ICompanyRow.TenantId))!.ValueGenerated = ValueGenerated.Never;
        var wrong = entity.GetKeys().Select(k => k.Properties).Concat(entity.GetIndexes().Select(i => i.Properties))
            .FirstOrDefault(columns => columns[0].Name != nameof(ICompanyRow.TenantId));
        if (wrong is not null)
        {
            throw new InvalidOperationException(
                $"{entity.ClrType.Name}: a key or index on ({string.Join(", ", wrong.Select(p => p.Name))}) must start with TenantId.");
        }
    }

    private sealed class RecordIdConverter() : ValueConverter<RecordId, long>(id => id.Value, value => new RecordId(value));

    /// <summary>Times are stored in UTC (rule 4). A local time is a mistake in the code, so it is refused.</summary>
    private sealed class UtcConverter() : ValueConverter<DateTime, DateTime>(
        time => Utc(time), time => DateTime.SpecifyKind(time, DateTimeKind.Utc));

    private static DateTime Utc(DateTime time) => time.Kind == DateTimeKind.Utc
        ? time
        : throw new InvalidOperationException("Only UTC times are stored. Use IClock.");
}
