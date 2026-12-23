using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform;

public static class SecretKeys
{
    public const string Folder = "Secrets:KeyFolder";

    /// <summary>
    /// The key that protects the secrets in the database, such as second factors. It is in a folder outside the database
    /// (T-14), and the backup must hold it. Every process that reads the secrets uses the same folder.
    /// </summary>
    public static IServiceCollection AddSecretKeys(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var folder = configuration[Folder];
        if (string.IsNullOrWhiteSpace(folder))
        {
            throw new InvalidOperationException($"Set {Folder}. Without it every second factor stops working after a restart.");
        }

        var protection = services.AddDataProtection().SetApplicationName("erp").PersistKeysToFileSystem(new DirectoryInfo(folder));
        if (OperatingSystem.IsWindows())
        {
            protection.ProtectKeysWithDpapi(protectToLocalMachine: true);
        }

        return services;
    }
}
