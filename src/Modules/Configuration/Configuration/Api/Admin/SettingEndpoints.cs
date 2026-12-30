using System.Globalization;
using System.Text.Json;
using Erp.Configuration.Changes;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Erp.Configuration.Api.Admin;

/// <summary>One setting with every level (settings-api "SettingDetail").</summary>
public sealed record SettingDetail(string Key, Text2 Name, Text2 Effect, string Group, bool Fixed) : SettingRow(Key, Name, Effect, Group, Fixed)
{
    public required Text2 Example { get; init; }

    /// <summary>What is allowed at this place now.</summary>
    public required ValueRange Range { get; init; }

    /// <summary>The narrower range that this place itself set. Null when it only follows the ones above it.</summary>
    public ValueRange? OwnRange { get; init; }

    public required IReadOnlyList<SettingLevel> AllowedLevels { get; init; }
    public required IReadOnlyList<string> RecordTypes { get; init; }
    public required IReadOnlyList<string> DependsOn { get; init; }
    public required IReadOnlyList<LevelExplained> Levels { get; init; }
    public required IReadOnlyList<HistoryLine> History { get; init; }
    public required IReadOnlyList<Option> Options { get; init; }

    /// <summary>The dates of the place are in this one.</summary>
    public string? TimeZone { get; init; }
}

/// <param name="Name">Null for a market without a row of its own yet (T245). The screen then names it from its code.</param>
public sealed record MarketPlace(string Code, Text2? Name);

public sealed record CompanyChoice(string TenantId, string Code, Text2 Name, string Market, string TimeZone);

/// <summary>Where a setting can be looked at: the markets, and the companies that fit a search.</summary>
public sealed record SettingPlaces(IReadOnlyList<MarketPlace> Markets, IReadOnlyList<CompanyChoice> Companies);

/// <summary>The catalogue of the platform admin. The base lets only a member of the platform into /api/admin (T-12).</summary>
internal static class SettingEndpoints
{
    private const string Permission = "settings.view";
    private const int MostCompanies = 20;

    public static void Map(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/admin/settings", async (
            string? q, string? group, string? level, string? scopeId, bool? ownValuesOnly, string? cursor, SettingList list, IPermissions can, CancellationToken ct) =>
        {
            await can.NeedAsync(Permission, ct);
            return TypedResults.Ok(await list.FindAsync(Place(level, scopeId), new SettingSearch(q, group, ownValuesOnly ?? false, cursor), ct));
        });
        routes.MapGet("/api/admin/settings/{key}", async (
            string key, int? tenantId, string? market, RecordId? legalEntityId, RecordId? branchId, ExplainValue explain, IPermissions can, CancellationToken ct) =>
        {
            await can.NeedAsync(Permission, ct);
            if ((tenantId is not null && market is not null) || (tenantId is null && (legalEntityId ?? branchId) is not null))
            {
                throw new DomainException(ErrorCode.NotValid);
            }

            var place = tenantId is { } tenant ? AskedPlace.Company(tenant) with { LegalEntityId = legalEntityId, BranchId = branchId }
                : market is not null ? AskedPlace.Market(market) : AskedPlace.Platform;
            return TypedResults.Ok(Detail(await explain.FindAsync(key, place, ct)));
        });
        routes.MapGet("/api/admin/setting-places", async (string? q, PlatformSettingsContext db, ICompanyDirectory companies, IPermissions can, CancellationToken ct) =>
        {
            await can.NeedAsync(Permission, ct);
            // The platform has a row there too, and it is nobody's company.
            var all = (await companies.ListAsync(ct)).Where(c => !c.Place.IsPlatform).ToList();
            var markets = await db.Markets.AsNoTracking().Select(m => new MarketPlace(m.Code, new Text2(m.NameAr, m.NameEn))).ToListAsync(ct);
            markets.AddRange(all.Select(c => c.MarketCode).Distinct().Where(m => markets.All(k => k.Code != m)).Order(StringComparer.Ordinal).Select(m => new MarketPlace(m, null)));
            var text = CatalogueText.Fold(q?.Trim() ?? "");
            return TypedResults.Ok(new SettingPlaces(
                markets,
                [
                    .. all.Where(c => Text(c.Place.TenantId) == text || CatalogueText.Fold($"{c.Name.Ar}\n{c.Name.En}\n{c.Place.Code}").Contains(text, StringComparison.Ordinal)).OrderBy(c => c.Name.Ar, StringComparer.Ordinal)
                        .Take(MostCompanies).Select(c => new CompanyChoice(Text(c.Place.TenantId), c.Place.Code, c.Name, c.MarketCode, c.TimeZone)),
                ]));
        });
    }

    internal static string Text(int tenantId) => tenantId.ToString(CultureInfo.InvariantCulture);

    /// <summary>The business type and the contract have screens of their own, where a version is made and published (T248, T277).</summary>
    private static AskedPlace Place(string? level, string? scopeId) => level switch
    {
        null or "platform" when scopeId is null => AskedPlace.Platform,
        "market" when scopeId is { Length: > 0 } => AskedPlace.Market(scopeId),
        "company" when int.TryParse(scopeId, NumberStyles.None, CultureInfo.InvariantCulture, out var tenant) => AskedPlace.Company(tenant),
        _ => throw new DomainException(ErrorCode.NotValid),
    };

    private static SettingDetail Detail(ValueExplained found)
    {
        var definition = found.Definition;
        var row = SettingList.Row(definition, found.Value, found.Source, found.LockedBy);
        return new SettingDetail(row.Key, row.Name, row.Effect, row.Group, false)
        {
            CatalogueId = row.CatalogueId, Kind = row.Kind, Shape = row.Shape, Value = row.Value, Source = row.Source, LockedBy = row.LockedBy, ChangeableBy = row.ChangeableBy,
            CanChange = found.CanChange, NextChange = found.NextChange, LastChange = found.History is [var last, ..] ? new LastChange(last.SetBy.At, last.SetBy.By) : null,
            Example = definition.Example, Range = found.Range, OwnRange = found.OwnRange, AllowedLevels = [.. Enum.GetValues<SettingLevel>().Where(definition.Allows)],
            RecordTypes = definition.RecordTypes, DependsOn = definition.DependsOn, Levels = found.Levels, History = found.History, Options = found.Options, TimeZone = found.TimeZone,
        };
    }
}
