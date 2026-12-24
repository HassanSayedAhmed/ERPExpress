namespace Erp.Workspace.Lists;

/// <summary>The limits of every list. They are read from the server's settings file until the settings core of 010 is there (stage 2).</summary>
public sealed class ListSettings
{
    public const string Section = "Lists";

    public int PageSize { get; set; } = 50;

    public int MaxPageSize { get; set; } = 200;

    /// <summary>More than this is refused with words that say so. A file is never cut in silence.</summary>
    public int MaxExportRows { get; set; } = 50_000;

    public int MaxBulkRecords { get; set; } = 200;

    /// <summary>For one filter, such as many states.</summary>
    public int MaxFilterValues { get; set; } = 100;
}
