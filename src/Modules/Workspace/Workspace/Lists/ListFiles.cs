using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;

namespace Erp.Workspace.Lists;

public enum FileFormat
{
    Xlsx,
    Csv,
}

public sealed record ExportFile(string Name, string ContentType, Stream Content);

/// <summary>Writes the rows of a list to a file, in the language of the person and the time of the company.</summary>
internal sealed class ListFiles(IReadOnlyList<ListColumnRules> columns, bool isEnglish, TimeZoneInfo zone)
{
    /// <summary>The first row is the heads.</summary>
    public const int MaxExcelRows = 1_048_575;

    private const int MaxExcelText = 32_767;

    private readonly List<Dictionary<string, string>> _words = [.. columns.Select(c => c.Column.Options.ToDictionary(o => o.Value, o => Say(o.Name, isEnglish)))];

    public Stream Write(FileFormat format, Text2 name, IReadOnlyList<object?[]> rows) => format == FileFormat.Csv ? Csv(rows) : Excel(Say(name, isEnglish), rows);

    private MemoryStream Excel(string name, IReadOnlyList<object?[]> rows)
    {
        using var book = new XLWorkbook();
        var sheet = book.AddWorksheet(string.Concat(name.Where(c => !"[]:*?/\\'".Contains(c, StringComparison.Ordinal))) is { Length: > 0 } clean ? clean[..Math.Min(clean.Length, 31)] : "1");
        sheet.RightToLeft = !isEnglish;
        for (var c = 0; c < columns.Count; c++)
        {
            sheet.Cell(1, c + 1).Value = Say(columns[c].Column.Name, isEnglish);
            if (columns[c].Kind is ColumnKind.Date or ColumnKind.Time)
            {
                sheet.Column(c + 1).Style.NumberFormat.Format = columns[c].Kind == ColumnKind.Date ? "yyyy-mm-dd" : "yyyy-mm-dd hh:mm";
                sheet.Column(c + 1).Width = 18;
            }
        }

        sheet.Row(1).Style.Font.Bold = true;
        sheet.SheetView.FreezeRows(1);
        for (var r = 0; r < rows.Count; r++)
        {
            for (var c = 0; c < columns.Count; c++)
            {
                // A text stays a text here, so «=1+1» from a person is never worked out as a formula.
                sheet.Cell(r + 2, c + 1).Value = Plain(rows[r][c], c) switch
                {
                    null => Blank.Value,
                    decimal number => number,
                    DateTime time => time,
                    string { Length: > MaxExcelText } text => $"{text[..(MaxExcelText - 1)]}…",
                    var other => (string)other,
                };
            }
        }

        var file = new MemoryStream();
        book.SaveAs(file);
        file.Position = 0;
        return file;
    }

    /// <summary>With the mark that makes Excel read Arabic.</summary>
    private MemoryStream Csv(IReadOnlyList<object?[]> rows)
    {
        var file = new MemoryStream();
        using (var writer = new StreamWriter(file, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true), leaveOpen: true) { NewLine = "\r\n" })
        {
            writer.WriteLine(string.Join(',', columns.Select(c => CsvText(Say(c.Column.Name, isEnglish)))));
            foreach (var row in rows)
            {
                writer.WriteLine(string.Join(',', row.Select((value, c) => Plain(value, c) switch
                {
                    null => "",
                    decimal number => number.ToString("0.############################", CultureInfo.InvariantCulture),
                    DateTime time => time.ToString(columns[c].Kind == ColumnKind.Date ? "yyyy-MM-dd" : "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    var other => CsvText((string)other),
                })));
            }
        }

        file.Position = 0;
        return file;
    }

    /// <summary>A text that starts like a formula gets a quote in front. Else a spreadsheet would run what a customer typed.</summary>
    private static string CsvText(string text)
    {
        var safe = text.Length > 0 && "=+-@\t\r".Contains(text[0], StringComparison.Ordinal) ? $"'{text}" : text;
        return safe.AsSpan().IndexOfAny(",\"\r\n") >= 0 ? $"\"{safe.Replace("\"", "\"\"", StringComparison.Ordinal)}\"" : safe;
    }

    private object? Plain(object? value, int column) => value switch
    {
        null => null,
        string text => text,
        decimal number => number,
        int or long => Convert.ToDecimal(value, CultureInfo.InvariantCulture),
        DateTime time => TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(time, DateTimeKind.Utc), zone),
        DateOnly day => day.ToDateTime(TimeOnly.MinValue),
        bool yes => (yes, isEnglish) switch { (true, true) => "Yes", (false, true) => "No", (true, false) => "أيوه", _ => "لأ" },
        // Text, because a spreadsheet loses the last digits of such a long number.
        RecordId id => id.ToString(),
        _ => _words[column].GetValueOrDefault(ListColumnRules.EnumCode(value), ListColumnRules.EnumCode(value)),
    };

    private static string Say(Text2 text, bool isEnglish) => isEnglish ? text.En : text.Ar;
}
