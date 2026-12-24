using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using Erp.Kernel.Ids;
using Erp.Platform.Data;
using Erp.Workspace.Contracts;

namespace Erp.Workspace.Lists;

public enum ColumnKind
{
    Text,
    Number,
    Date,
    Time,
    YesNo,
    Choice,
    Record,
}

/// <summary>What a column can do, worked out from its expression. It also turns text from an address into a value.</summary>
public sealed class ListColumnRules
{
    public ListColumnRules(ListColumn column)
    {
        Column = column;
        Type = Nullable.GetUnderlyingType(column.Value.ReturnType) ?? column.Value.ReturnType;
        Kind = Type switch
        {
            _ when Type == typeof(string) => ColumnKind.Text,
            _ when Type == typeof(int) || Type == typeof(long) || Type == typeof(decimal) => ColumnKind.Number,
            _ when Type == typeof(DateOnly) => ColumnKind.Date,
            _ when Type == typeof(DateTime) => ColumnKind.Time,
            _ when Type == typeof(bool) => ColumnKind.YesNo,
            _ when Type == typeof(RecordId) => ColumnKind.Record,
            { IsEnum: true } => ColumnKind.Choice,
            _ => throw new InvalidOperationException($"The column «{column.Key}» has the type {Type.Name}, and a list cannot show it."),
        };
        var marks = new MarkFinder();
        marks.Visit(column.Value);
        if (marks.HasSecret)
        {
            throw new InvalidOperationException($"The column «{column.Key}» reads a secret.");
        }

        IsPersonal = marks.HasPersonal;
        if (Kind == ColumnKind.Choice && Enum.GetValues(Type).Cast<object>().FirstOrDefault(v => column.Options.All(o => o.Value != EnumCode(v))) is { } silent)
        {
            throw new InvalidOperationException($"The column «{column.Key}» has no words for «{EnumCode(silent)}».");
        }
    }

    public ListColumn Column { get; }

    public Type Type { get; }

    public ColumnKind Kind { get; }

    public bool IsPersonal { get; }

    /// <summary>The order of a choice in the database is the order of its English code, which means nothing to a person.</summary>
    public bool CanSort => Kind is ColumnKind.Text or ColumnKind.Number or ColumnKind.Date or ColumnKind.Time;

    public static string EnumCode(object value) => JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString()!);

    /// <summary>Null when the text is not a value of this column. A day in a <see cref="ColumnKind.Time"/> column is read by the caller.</summary>
    public object? Read(string text) => Kind switch
    {
        ColumnKind.Text => text,
        ColumnKind.Number when Type == typeof(decimal) => decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var d) ? d : null,
        ColumnKind.Number when Type == typeof(int) => int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var i) ? i : null,
        ColumnKind.Number => long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var l) ? l : null,
        ColumnKind.Date => ReadDay(text),
        ColumnKind.Time => DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var t) ? t : null,
        ColumnKind.YesNo => bool.TryParse(text, out var b) ? b : null,
        ColumnKind.Record => RecordId.TryParse(text, null, out var id) ? id : null,
        _ => Enum.GetValues(Type).Cast<object>().FirstOrDefault(v => EnumCode(v) == text),
    };

    public static object? ReadDay(string text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    /// <summary>Finds the marks of the fields that an expression reads. So a personal field cannot slip out because a module forgot to say it.</summary>
    private sealed class MarkFinder : ExpressionVisitor
    {
        public bool HasPersonal { get; private set; }

        public bool HasSecret { get; private set; }

        protected override Expression VisitMember(MemberExpression node)
        {
            HasPersonal |= node.Member.GetCustomAttribute<PersonalAttribute>() is not null;
            HasSecret |= node.Member.GetCustomAttribute<SecretAttribute>() is not null;
            return base.VisitMember(node);
        }
    }
}
