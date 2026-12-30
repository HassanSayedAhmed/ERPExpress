using System.Collections.Frozen;
using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Kernel.Ids;

namespace Erp.Configuration.Resolution;

/// <summary>A row in memory that starts to count at a time. Cancelled rows are not read at all.</summary>
public interface ITimed
{
    RecordId Id { get; }

    DateTime From { get; }

    /// <summary>Null for a value that belongs to a version of a set, which has no change of its own here.</summary>
    RecordId? ChangeId { get; }
}

/// <param name="Value">Null for «ارجع للموروث».</param>
public sealed record TimedValue(RecordId Id, JsonElement? Value, bool IsLocked, DateTime From, RecordId? ChangeId) : ITimed
{
    /// <summary>The admin kept it outside a newer range, so the range is not asked about it.</summary>
    public bool IsRangeException { get; init; }
}

/// <summary>A narrower range at one place (FR-040). Null: the place has none of its own from this time.</summary>
public sealed record TimedPolicy(RecordId Id, ValueRange? Range, DateTime From, RecordId? ChangeId) : ITimed;

/// <summary>What one level says about one item of a list. A null leaves what is above it.</summary>
public sealed record TimedState(
    RecordId Id, OptionStatus? Status, int? SortOrder, string? NameAr, string? NameEn, bool IsLocked, DateTime From, RecordId? ChangeId) : ITimed;

/// <summary>The version of a setting set that a company goes on.</summary>
public sealed record TimedSet(RecordId Id, RecordId VersionId, DateTime From, RecordId? ChangeId) : ITimed;

/// <summary>Whose row it is: a setting or an item (<paramref name="Name"/>), at one level, for one market, company or branch.</summary>
public readonly record struct Slot(string Name, SettingLevel Level, string ScopeId)
{
    public static Slot Of(RecordId item, SettingLevel level, string scopeId) => new(item.ToString(), level, scopeId);
}

/// <summary>Rows by slot, in the order of their start. It never changes: a change gives a new table.</summary>
public sealed class TimedTable<T> where T : class, ITimed
{
    private readonly FrozenDictionary<Slot, T[]> _rows;

    public TimedTable(IEnumerable<(Slot Slot, T Row)> rows) => _rows = rows.GroupBy(r => r.Slot, r => r.Row)
        .ToFrozenDictionary(g => g.Key, g => g.OrderBy(r => r.From).ThenBy(r => r.Id).ToArray());

    /// <summary>The latest start that is not later than the time. For the same start, the higher id wins (data-model "SettingValue").</summary>
    public T? InForce(Slot slot, DateTime at) => _rows.TryGetValue(slot, out var rows) ? rows.InForce(at) : null;

    /// <summary>What starts after the time, the nearest first.</summary>
    public IEnumerable<T> After(Slot slot, DateTime at) => _rows.TryGetValue(slot, out var rows) ? rows.Where(r => r.From > at) : [];

    /// <summary>Every row of a setting or of an item, at any time. With markets, the rows of the other markets are left out.</summary>
    public IEnumerable<T> OfName(string name, IReadOnlyCollection<string>? markets = null) => _rows
        .Where(r => r.Key.Name == name && (markets is null || r.Key.Level != SettingLevel.Market || markets.Contains(r.Key.ScopeId))).SelectMany(r => r.Value);

    public IEnumerable<(Slot Slot, T Row)> All => _rows.SelectMany(r => r.Value.Select(v => (r.Key, v)));

    public TimedTable<T> With(IEnumerable<(Slot Slot, T Row)> more) => new(All.Concat(more));

    public TimedTable<T> Without(IReadOnlySet<RecordId> changes) => new(All.Where(r => r.Row.ChangeId is not { } change || !changes.Contains(change)));
}

public static class TimedRows
{
    /// <param name="inOrder">In the order of their start, and then of their id.</param>
    /// <param name="at">The time that is asked about.</param>
    public static T? InForce<T>(this IReadOnlyList<T> inOrder, DateTime at) where T : class, ITimed
    {
        ArgumentNullException.ThrowIfNull(inOrder);
        for (var i = inOrder.Count - 1; i >= 0; i--)
        {
            if (inOrder[i].From <= at)
            {
                return inOrder[i];
            }
        }

        return null;
    }
}
