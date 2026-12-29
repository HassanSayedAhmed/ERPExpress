using System.Security.Cryptography;
using System.Text.Json;
using Erp.Kernel.Errors;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Events;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Erp.Platform.Http;

/// <summary>The answer of a call that must not run twice. The same key gives the same answer again.</summary>
public sealed class IdempotentCall : CompanyRow
{
    public required string Key { get; init; }

    /// <summary>A hash of the person, the route and the body. The same key with other data is a mistake, not a repeat.</summary>
    public required string RequestHash { get; init; }

    public int Status { get; set; }

    /// <summary>Ids, amounts, times and codes only. <see cref="SavedAnswer"/> refuses the rest.</summary>
    public string? Answer { get; set; }
}

/// <summary>Marks a route that needs the key. The marks are checked against the API contract by a test.</summary>
public sealed class IdempotencyKeyNeeded;

public static class Idempotency
{
    public const string Header = "Idempotency-Key";

    private const int MaxKey = 100;

    /// <summary>For a route of one company that moves money or can run twice. The key and the change are saved together.</summary>
    public static RouteHandlerBuilder OnlyOnce(this RouteHandlerBuilder route) =>
        route.WithMetadata(new IdempotencyKeyNeeded()).AddEndpointFilter(RunOnceAsync);

    /// <summary>Lets the body be read again. It goes before the routes.</summary>
    public static IApplicationBuilder UseIdempotencyKeys(this IApplicationBuilder app) => app.Use((http, next) =>
    {
        if (http.GetEndpoint()?.Metadata.GetMetadata<IdempotencyKeyNeeded>() is not null)
        {
            http.Request.EnableBuffering();
        }

        return next(http);
    });

    private static async ValueTask<object?> RunOnceAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var key = http.Request.Headers[Header].ToString().Trim();
        if (key.Length is 0 or > MaxKey)
        {
            throw new DomainException(ErrorCode.IdempotencyKeyNeeded);
        }

        var ct = http.RequestAborted;
        var hash = await HashAsync(http, ct);
        var db = http.RequestServices.GetRequiredService<EventContext>();
        object? answer = null;
        await db.Session.InTransactionAsync(
            async inner =>
            {
                // The lock makes a second call with the same key wait for the first one, also when the row is not there yet.
                var before = await db.Calls.FromSql($"select * from evt.IdempotentCall with (updlock, holdlock) where [Key] = {SqlCode.Of(key)}").SingleOrDefaultAsync(inner);
                if (before is not null)
                {
                    answer = before.RequestHash == hash
                        ? before.Answer is null ? Results.StatusCode(before.Status) : Results.Text(before.Answer, "application/json", statusCode: before.Status)
                        : throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { [Header] = "used_for_other_data" });
                    return;
                }

                // A refusal is an exception, so it rolls back and the key stays free for a corrected call.
                answer = await next(context);
                var json = http.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
                var value = answer is IValueHttpResult found ? found.Value : answer is IResult ? null : answer;
                if (value is not null && SavedAnswer.FirstRefused(value.GetType()) is { } refused)
                {
                    throw new InvalidOperationException($"{refused} cannot be in a saved answer. Give an id, or mark a code with NotPersonal.");
                }

                db.Calls.Add(new IdempotentCall
                {
                    Key = key,
                    RequestHash = hash,
                    Status = (answer as IStatusCodeHttpResult)?.StatusCode ?? StatusCodes.Status200OK,
                    Answer = value is null ? null : JsonSerializer.Serialize(value, value.GetType(), json),
                });
                await db.SaveChangesAsync(inner);
            },
            ct);
        return answer;
    }

    private static async Task<string> HashAsync(HttpContext http, CancellationToken ct)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var person = http.RequestServices.GetRequiredService<CallContext>().SignedIn.UserId;
        hash.AppendData(System.Text.Encoding.UTF8.GetBytes($"{person}\n{http.Request.Method}\n{http.Request.Path}{http.Request.QueryString}\n"));
        http.Request.Body.Position = 0;
        var buffer = new byte[8192];
        int read;
        while ((read = await http.Request.Body.ReadAsync(buffer, ct)) > 0)
        {
            hash.AppendData(buffer, 0, read);
        }

        return Convert.ToHexStringLower(hash.GetHashAndReset());
    }
}
