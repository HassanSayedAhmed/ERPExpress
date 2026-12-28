using Erp.Kernel.Ids;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Erp.Configuration.Data;

/// <summary>
/// A row that starts to count at a time (C-04). It is added and never edited or deleted, so the same question about the same
/// time always gets the same answer. Only <see cref="CancelledAt"/> is set later, and only before the start.
/// </summary>
public interface IStartsOn
{
    RecordId Id { get; }

    DateTime EffectiveFrom { get; }

    DateTime? CancelledAt { get; set; }

    /// <summary>Who, why and with which approval.</summary>
    RecordId ChangeId { get; }
}

internal static class StartsOnRules
{
    /// <summary>What the base fills on each save.</summary>
    private static readonly HashSet<string> Free = [nameof(IStartsOn.CancelledAt), "ChangedAt", "ChangedBy", "RowVersion"];

    public static void Check(IReadOnlyList<EntityEntry> changes, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(changes);
        foreach (var change in changes.Where(c => c.Entity is IStartsOn))
        {
            var row = (IStartsOn)change.Entity;
            var name = change.Metadata.ClrType.Name;
            if (change.State == EntityState.Deleted
                || (change.State == EntityState.Modified && change.Properties.Any(p => p.IsModified && !Free.Contains(p.Metadata.Name))))
            {
                throw new InvalidOperationException($"{name} is never edited or deleted. Add a new row.");
            }

            if (change.State == EntityState.Modified && change.Property(nameof(IStartsOn.CancelledAt)).OriginalValue is not null)
            {
                throw new InvalidOperationException($"{name} is cancelled already.");
            }

            if (change.State == EntityState.Modified && row.EffectiveFrom <= now)
            {
                throw new InvalidOperationException($"{name} has started, so it cannot be cancelled.");
            }
        }
    }

    public static void NotCancelledAfterStart<T>(this TableBuilder<T> table, string name) where T : class, IStartsOn =>
        table.HasCheckConstraint($"CK_{name}_Cancelled", "[CancelledAt] is null or [CancelledAt] < [EffectiveFrom]");
}
