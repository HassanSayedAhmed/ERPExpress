using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Erp.Platform;

public static class LocalSettings
{
    /// <summary>The migrator writes it with <c>--reset</c>: connections and passwords of this machine. It is not in git.</summary>
    public const string FileName = "connections.json";

    /// <summary>A second set of local databases beside the usual one, for example for the browser tests.</summary>
    public const string SetVariable = "ERP_SET";

    public static string? Set => Environment.GetEnvironmentVariable(SetVariable) is { Length: > 0 } set ? set : null;

    public static string Folder(string root) => Set is { } set ? Path.Combine(root, ".local", set) : Path.Combine(root, ".local");

    /// <summary>On a developer's machine only. A server gets its settings from outside the program's folder.</summary>
    public static void AddLocalSettings(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        if (builder.Environment.IsDevelopment() && FindRoot() is { } root)
        {
            builder.Configuration.AddJsonFile(Path.Combine(Folder(root), FileName), optional: true);
        }
    }

    /// <summary>The folder of the repository, from wherever the program was started.</summary>
    public static string? FindRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "Erp.slnx")))
            {
                return folder.FullName;
            }
        }

        return null;
    }
}
