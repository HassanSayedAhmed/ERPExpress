using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Platform.Context;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Erp.Platform.Http;

/// <summary>The one shape of an error (foundation-api "Problem").</summary>
public sealed record Problem(string Code, string Title, int Status)
{
    public string? Detail { get; init; }
    public IReadOnlyDictionary<string, string>? Fields { get; init; }
    public string? ChangedBy { get; init; }
    public DateTime? ChangedAt { get; init; }
}

/// <summary>Turns every refusal and every fault into a <see cref="Problem"/>. A fault gives no details away.</summary>
public sealed partial class ProblemAnswers(ILogger<ProblemAnswers> log) : IExceptionHandler
{
    public const string ContentType = "application/problem+json";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
    };

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        switch (exception)
        {
            case DomainException refusal:
                await WriteAsync(httpContext, refusal, cancellationToken);
                break;
            case BadHttpRequestException:
                // A body that is not JSON, or an id that is not a number.
                await WriteAsync(httpContext, new DomainException(ErrorCode.NotValid), cancellationToken);
                break;
            case OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested:
                httpContext.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
                break;
            default:
                // The path has no personal data (Privacy: only ids). The body is never logged (T-14).
                LogFault(log, exception, httpContext.Request.Method, httpContext.Features.Get<IExceptionHandlerFeature>()?.Endpoint?.DisplayName, httpContext.TraceIdentifier);
                await WriteAsync(httpContext, new DomainException(ErrorCode.Unexpected, httpContext.TraceIdentifier), cancellationToken);
                break;
        }

        return true;
    }

    /// <summary>For an answer that has a status and no body yet, such as a route that does not exist.</summary>
    public static Task WriteStatusAsync(HttpContext http)
    {
        ArgumentNullException.ThrowIfNull(http);
        var code = http.Response.StatusCode switch
        {
            StatusCodes.Status401Unauthorized => ErrorCode.NotSignedIn,
            StatusCodes.Status403Forbidden => ErrorCode.NotAllowed,
            StatusCodes.Status404NotFound => ErrorCode.NotFound,
            StatusCodes.Status429TooManyRequests => ErrorCode.TooManyTries,
            >= 500 => ErrorCode.Unexpected,
            _ => ErrorCode.NotValid,
        };
        return WriteAsync(http, new DomainException(code with { Status = http.Response.StatusCode }), http.RequestAborted);
    }

    private static async Task WriteAsync(HttpContext http, DomainException refusal, CancellationToken ct)
    {
        var problem = new Problem(refusal.Code.Code, IsEnglish(http) ? refusal.Code.TitleEn : refusal.Code.TitleAr, refusal.Code.Status)
        {
            Detail = refusal.Detail,
            Fields = refusal.FieldTexts?.ToDictionary(f => f.Key, f => IsEnglish(http) ? f.Value.En : f.Value.Ar) ?? refusal.Fields,
            ChangedAt = refusal.ChangedAt,
            ChangedBy = refusal.ChangedByUserId is { } by
                ? await http.RequestServices.GetRequiredService<IPersonNames>().FindAsync(new RecordId(by), ct)
                : null,
        };
        http.Response.StatusCode = refusal.Code.Status;
        await http.Response.WriteAsJsonAsync(problem, Json, ContentType, ct);
    }

    /// <summary>Arabic unless the screen asks for English.</summary>
    public static bool IsEnglish(HttpContext http) =>
        http.Request.Headers.AcceptLanguage.ToString().TrimStart().StartsWith("en", StringComparison.OrdinalIgnoreCase);

    [LoggerMessage(LogLevel.Error, "{Method} {Route} failed. Request {RequestId}")]
    private static partial void LogFault(ILogger log, Exception e, string method, string? route, string requestId);
}
