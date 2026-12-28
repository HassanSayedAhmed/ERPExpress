using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Erp.Api.Realtime;
using Erp.Configuration.Access;
using Erp.Platform;
using Erp.Platform.Context;
using Erp.Platform.Http;
using Microsoft.AspNetCore.HttpOverrides;

namespace Erp.Api;

/// <summary>Builds the API. The tests build the same one, with their own databases.</summary>
public static class ApiHost
{
    /// <param name="args">From the command line.</param>
    /// <param name="change">What a test changes before the build.</param>
    /// <param name="more">Routes of a test.</param>
    public static WebApplication Create(string[] args, Action<WebApplicationBuilder>? change = null, Action<IEndpointRouteBuilder>? more = null)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddLocalSettings();
        builder.WebHost.ConfigureKestrel(k => k.AddServerHeader = false);
        change?.Invoke(builder);

        var modules = builder.Services.AddErp(builder.Configuration);
        builder.Services.AddExceptionHandler<ProblemAnswers>();
        builder.Services.AddRateLimiter(limits => limits.RejectionStatusCode = StatusCodes.Status429TooManyRequests);
        builder.Services.ConfigureHttpJsonOptions(json =>
        {
            json.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower));
            json.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
        });
        // A body that cannot be read is an error like any other, with the same shape.
        builder.Services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);
        builder.Services.AddOpenApi();
        builder.Services.AddSecretKeys(builder.Configuration);
        builder.Services.AddConfigPush();
        // Caddy is on the same machine (T-26). Only it may say who the caller is.
        builder.Services.Configure<ForwardedHeadersOptions>(o =>
        {
            o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            o.KnownProxies.Add(IPAddress.Loopback);
        });

        var app = builder.Build();
        app.UseForwardedHeaders();
        app.UseConfigVersion();
        app.UseExceptionHandler(_ => { });
        app.UseStatusCodePages(status => ProblemAnswers.WriteStatusAsync(status.HttpContext));
        app.UseRouting();
        app.UseRateLimiter();
        app.UseCallContext();
        app.UseFeatureAccess();
        app.UseIdempotencyKeys();
        app.MapConfigPush();
        app.MapGet("/health", () => Results.Ok()).ExcludeFromDescription();
        foreach (var module in modules)
        {
            module.MapEndpoints(app);
        }

        more?.Invoke(app);
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        return app;
    }
}
