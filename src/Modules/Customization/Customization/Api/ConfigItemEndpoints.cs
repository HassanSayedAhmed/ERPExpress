using System.Text.Json;
using Erp.Customization.Contracts;
using Erp.Customization.Items;
using Erp.Kernel.Errors;
using Erp.Platform.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Erp.Customization.Api;

public sealed record DraftInput(JsonElement Body, string? Version);

public sealed record PublishInput(string? Reason, int? RestoresVersionNo, string? Version);

/// <summary>
/// Custom fields, layouts, numbering, workflows, roles, notification rules and homes, all with the same four calls.
/// Each type has its own permissions, so a person who changes layouts cannot change roles.
/// </summary>
internal static class ConfigItemEndpoints
{
    public static void Map(IEndpointRouteBuilder routes)
    {
        var items = routes.MapGroup("/api/app/config-items").AddEndpointFilter(KnownTypeAsync);
        items.MapGet("/{type}", async (string type, ItemPages pages, IPermissions can, CancellationToken ct) =>
        {
            await can.NeedAsync(Permission(type, "view"), ct);
            return TypedResults.Ok(await pages.ListAsync(type, ct));
        });
        items.MapGet("/{type}/{key}", async (string type, string key, int? versionNo, ItemPages pages, IPermissions can, CancellationToken ct) =>
        {
            await can.NeedAsync(Permission(type, "view"), ct);
            return TypedResults.Ok(await pages.FindAsync(type, key, versionNo, ct));
        });
        items.MapPut("/{type}/{key}", async (string type, string key, DraftInput input, IConfigItems store, ItemPages pages, IPermissions can, CancellationToken ct) =>
        {
            await can.NeedAsync(Permission(type, "edit"), ct);
            await store.SaveDraftAsync(type, key, input.Body, input.Version, ct);
            return TypedResults.Ok(await pages.FindAsync(type, key, null, ct));
        });
        items.MapPost("/{type}/{key}/publish", async (string type, string key, PublishInput input, IConfigItems store, ItemPages pages, IPermissions can, CancellationToken ct) =>
        {
            await can.NeedAsync(Permission(type, "publish"), ct);
            await (input.RestoresVersionNo is { } old
                ? store.RestoreAsync(type, key, old, input.Reason ?? "", input.Version, ct)
                : store.PublishAsync(type, key, input.Reason ?? "", input.Version, ct));
            return TypedResults.Ok(await pages.FindAsync(type, key, null, ct));
        });
    }

    private static string Permission(string type, string action) => $"config_item.{type}.{action}";

    private static ValueTask<object?> KnownTypeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var types = (IEnumerable<IConfigItemType>)context.HttpContext.RequestServices.GetService(typeof(IEnumerable<IConfigItemType>))!;
        return types.Any(t => t.Type == (string?)context.HttpContext.Request.RouteValues["type"])
            ? next(context)
            : throw new DomainException(ErrorCode.NotFound);
    }
}
