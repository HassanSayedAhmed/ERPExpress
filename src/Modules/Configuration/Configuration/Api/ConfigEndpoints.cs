using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Resolution;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Erp.Configuration.Api;

/// <summary>What the screens of a company know about its settings. <c>/api/me/start</c> gives the same parts with the same names.</summary>
/// <param name="ConfigVersion">As in the header <c>X-Config-Version</c>.</param>
/// <param name="Features">Hidden ones are left out.</param>
/// <param name="Settings">Only those that a manifest marks «forScreens».</param>
/// <param name="Lists">The same, with the items that are on.</param>
/// <param name="Labels">The words that the company changed (T263 fills it).</param>
public sealed record ScreenConfig(
    string ConfigVersion, IReadOnlyDictionary<string, FeatureState> Features, IReadOnlyDictionary<string, JsonElement> Settings,
    IReadOnlyDictionary<string, IReadOnlyList<ScreenOption>> Lists, IReadOnlyDictionary<string, Text2> Labels);

public sealed record ScreenOption(RecordId Id, string Code, Text2 Name, JsonElement Fields);

internal static class ConfigEndpoints
{
    public static void Map(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/app/config", async (SettingsCache cache, CallContext call, IFeatureAccess access, CancellationToken ct) =>
            TypedResults.Ok(await FindAsync(cache, call, access, ct)));

    private static async Task<ScreenConfig> FindAsync(SettingsCache cache, CallContext call, IFeatureAccess access, CancellationToken ct)
    {
        var snapshot = await cache.GetAsync(call.Company.TenantId, ct);
        var features = new Dictionary<string, FeatureState>();
        foreach (var feature in snapshot.Platform.Features.Keys.Order(StringComparer.Ordinal))
        {
            if (await access.FindAsync(feature, ct) is { State: not FeatureState.Hidden and var state })
            {
                features[feature] = state;
            }
        }

        var shown = snapshot.Platform.Definitions.Values.Where(d => d.ForScreens).OrderBy(d => d.Key, StringComparer.Ordinal).ToList();
        return new ScreenConfig(
            snapshot.Version, features,
            shown.Where(d => d.Kind != SettingKind.List).ToDictionary(d => d.Key, d => snapshot.Find(d.Key, SettingPlace.Platform).Value),
            shown.Where(d => d.Kind == SettingKind.List).ToDictionary(d => d.Key, d => (IReadOnlyList<ScreenOption>)
                [.. snapshot.Options(d.Key, SettingPlace.Platform).Where(o => o.Status == OptionStatus.On).Select(o => new ScreenOption(o.Id, o.Code, o.Name, o.Fields))]),
            new Dictionary<string, Text2>());
    }
}
