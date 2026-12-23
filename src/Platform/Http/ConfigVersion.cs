using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform.Http;

/// <summary>The number of the settings that a call used (010 C-08). The Configuration module replaces it in stage 2.</summary>
public interface IConfigVersion
{
    string Current { get; }
}

internal sealed class NoConfigVersion : IConfigVersion
{
    public string Current => "0";
}

public static class ConfigVersionHeader
{
    public const string Name = "X-Config-Version";

    /// <summary>On every answer, also on an error, so a screen learns early that the settings changed.</summary>
    public static IApplicationBuilder UseConfigVersion(this IApplicationBuilder app) => app.Use((http, next) =>
    {
        http.Response.OnStarting(() =>
        {
            http.Response.Headers[Name] = http.RequestServices.GetRequiredService<IConfigVersion>().Current;
            return Task.CompletedTask;
        });
        return next(http);
    });
}
