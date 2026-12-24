using System.Text.Json;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Platform.Http;
using Erp.Workspace.Lists;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Erp.Workspace.Api;

public sealed record BulkInput(IReadOnlyList<RecordId>? Ids, JsonElement? Input);

/// <summary>One line for each record. The title is in the language of the person.</summary>
public sealed record BulkLine(RecordId Id, BulkState State, string? Code, string? Title);

/// <summary>What every list shares. The rows come from the endpoint of the module, through <see cref="Contracts.ILists"/>.</summary>
internal static class ListEndpoints
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        var lists = routes.MapGroup("/api/app/lists");
        lists.MapGet("/{listKey}", async (string listKey, ListService service, CancellationToken ct) => TypedResults.Ok(await service.InfoAsync(listKey, ct)));
        lists.MapGet("/{listKey}/export", async (string listKey, string? format, HttpRequest request, ListService service, CancellationToken ct) =>
        {
            var file = await service.ExportAsync(listKey, request.ReadListQuery(), Format(format), ProblemAnswers.IsEnglish(request.HttpContext), ct);
            return TypedResults.File(file.Content, file.ContentType, file.Name);
        });
        lists.MapPost("/{listKey}/actions/{action}", async (string listKey, string action, BulkInput input, HttpContext http, ListService service, CancellationToken ct) =>
        {
            var isEnglish = ProblemAnswers.IsEnglish(http);
            var results = await service.RunAsync(listKey, action, input.Ids ?? [], input.Input, ct);
            return TypedResults.Ok(results.Select(r => new BulkLine(r.Id, r.State, r.Code?.Code, isEnglish ? r.Code?.TitleEn : r.Code?.TitleAr)));
        });

        var views = routes.MapGroup("/api/app/saved-views");
        views.MapGet("/{listKey}", async (string listKey, ListService service, CancellationToken ct) => TypedResults.Ok(await service.ViewsAsync(listKey, ct)));
        views.MapPost("/{listKey}", async (string listKey, SavedViewInput input, ListService service, CancellationToken ct) =>
            TypedResults.Created((string?)null, await service.SaveViewAsync(listKey, null, input, ct)));
        views.MapPut("/{listKey}/{id}", async (string listKey, RecordId id, SavedViewInput input, ListService service, CancellationToken ct) =>
            TypedResults.Ok(await service.SaveViewAsync(listKey, id, input, ct)));
        views.MapDelete("/{listKey}/{id}", async (string listKey, RecordId id, ListService service, CancellationToken ct) =>
        {
            await service.DeleteViewAsync(listKey, id, ct);
            return TypedResults.NoContent();
        });
    }

    private static FileFormat Format(string? text) => text switch
    {
        null or "xlsx" => FileFormat.Xlsx,
        "csv" => FileFormat.Csv,
        _ => throw new DomainException(ErrorCode.NotValid, fields: new Dictionary<string, string> { ["format"] = "not_valid" }),
    };
}
