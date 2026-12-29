using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform.Http;

/// <summary>
/// The number of the settings that a call used (010 C-08), for the company of the call. The Configuration module supplies it.
/// </summary>
public interface IConfigVersion
{
    /// <summary>Null when the settings could not be read yet. It never fails, because it is on every answer, also on an error.</summary>
    ValueTask<string?> FindAsync(CancellationToken ct = default);
}

public static class ConfigVersionHeader
{
    public const string Name = "X-Config-Version";

    /// <summary>On every answer, also on an error, so a screen learns early that the settings changed.</summary>
    public static IApplicationBuilder UseConfigVersion(this IApplicationBuilder app) => app.Use((http, next) =>
    {
        http.Response.OnStarting(async () =>
        {
            if (await http.RequestServices.GetRequiredService<IConfigVersion>().FindAsync(http.RequestAborted) is { } version)
            {
                http.Response.Headers[Name] = version;
            }
        });
        return next(http);
    });
}
