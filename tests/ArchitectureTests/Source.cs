using System.Text.RegularExpressions;
using Erp.Platform;

namespace Erp.ArchitectureTests;

/// <summary>Reads the source files, for rules that the compiled code does not show.</summary>
internal static partial class Source
{
    public static readonly string Root = LocalSettings.FindRoot()!;

    public static IEnumerable<(string Path, string Code)> Files() =>
        Directory.EnumerateFiles(System.IO.Path.Combine(Root, "src"), "*.cs", SearchOption.AllDirectories)
            .Select(f => System.IO.Path.GetRelativePath(Root, f).Replace('\\', '/'))
            .Where(f => !f.Contains("/obj/", StringComparison.Ordinal) && !f.Contains("/bin/", StringComparison.Ordinal) && !f.Contains("/Migrations/", StringComparison.Ordinal))
            .Select(f => (f, Comments().Replace(File.ReadAllText(System.IO.Path.Combine(Root, f)), "")));

    /// <summary>Files outside <paramref name="allowed"/> that have the pattern.</summary>
    public static List<string> With(Regex pattern, params string[] allowed) =>
        [.. Files().Where(f => pattern.IsMatch(f.Code) && !allowed.Contains(f.Path)).Select(f => f.Path)];

    [GeneratedRegex(@"//.*?$", RegexOptions.Multiline)]
    private static partial Regex Comments();
}
