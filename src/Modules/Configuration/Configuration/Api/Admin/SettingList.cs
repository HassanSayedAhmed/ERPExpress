using System.Text.Json;
using Erp.Configuration.Changes;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.Api.Admin;

/// <summary>What a value means, for the screen that shows it: the unit, and the names of the choices.</summary>
public sealed record ShapeRow(string? Unit, IReadOnlyList<ChoiceRow> Choices);

public sealed record ChoiceRow(string Value, Text2 Name);

/// <param name="At">When it was saved.</param>
/// <param name="By">The name of the person. Null for a release or a job.</param>
public sealed record LastChange(DateTime At, string? By);

/// <summary>One line of «الاختيارات والحدود» (settings-api "SettingRow").</summary>
public record SettingRow(string Key, Text2 Name, Text2 Effect, string Group, bool Fixed)
{
    public string? CatalogueId { get; init; }
    public SettingKind? Kind { get; init; }
    public ShapeRow? Shape { get; init; }
    public JsonElement? Value { get; init; }
    public SettingLevel? Source { get; init; }
    public SettingLevel? LockedBy { get; init; }
    public SettingOwner? ChangeableBy { get; init; }
    public bool CanChange { get; init; }
    public DateTime? NextChange { get; init; }
    public LastChange? LastChange { get; init; }
}

public sealed record GroupRow(string Group, Text2 Name, int Count);

/// <param name="Items">The fixed rules come last.</param>
/// <param name="Groups">With how many settings of each group the search found, whichever group is open.</param>
/// <param name="NextCursor">Null on the last page.</param>
public sealed record SettingRows(IReadOnlyList<SettingRow> Items, IReadOnlyList<GroupRow> Groups, string? NextCursor);

/// <param name="Text">Arabic or English: a name, an effect, a module, a group, an ST number or a key.</param>
/// <param name="Group">Only this group.</param>
/// <param name="OwnValuesOnly">Only what the place itself has set.</param>
/// <param name="Cursor">The key of the last line of the page before.</param>
public sealed record SettingSearch(string? Text = null, string? Group = null, bool OwnValuesOnly = false, string? Cursor = null);

/// <summary>The catalogue with the value at one place (FR-001, FR-004, FR-022). The values come from memory; the drawer reads the stores.</summary>
public sealed class SettingList(
    SettingsCache cache, ExplainValue explain, IEnumerable<ManifestSource> sources, IServiceScopeFactory scopes, ICompanyDirectory companies, IPermissions permissions,
    IPersonNames names, IClock clock)
{
    private const int PageSize = 50;

    public async Task<SettingRows> FindAsync(AskedPlace asked, SettingSearch search, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(asked);
        ArgumentNullException.ThrowIfNull(search);
        var company = asked.TenantId is { } tenant ? (await companies.FindManyAsync([tenant], ct)).SingleOrDefault() ?? throw new DomainException(ErrorCode.NotFound) : null;
        var snapshot = await cache.GetAsync(asked.TenantId, ct);
        var platform = snapshot.Platform;
        if (asked.MarketCode is { } market && !platform.Markets.Contains(market) && (await companies.ListAsync(ct)).All(c => c.MarketCode != market))
        {
            throw new DomainException(ErrorCode.NotFound);
        }

        var facts = company is null ? new CompanyFacts(null, asked.MarketCode) : snapshot.Facts;
        var resolver = new Resolver(platform, snapshot.Company, facts);
        var (now, place) = (clock.UtcNow, asked.ToPlace());
        var modules = sources.ToDictionary(s => s.Manifest.Module.Code, s => s.Manifest.Module);
        var words = CatalogueText.Fold(search.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool Fits(params string[] texts) => words.Length == 0 || words.All(CatalogueText.Fold(string.Join('\n', texts)).Contains);
        bool FitsWords(Definition d)
        {
            var module = modules.GetValueOrDefault(d.Module);
            var group = CatalogueText.NameOf(d.Group);
            return Fits(d.Name.Ar, d.Name.En, d.Effect.Ar, d.Effect.En, d.Key, d.CatalogueId, group.Ar, group.En, module?.NameAr ?? d.Module, module?.NameEn ?? "");
        }

        var found = platform.Definitions.Values.Where(FitsWords)
            .Where(d => !search.OwnValuesOnly || HasOwn(d, snapshot, asked, resolver.ScopeOf(asked.Level, place, now) ?? "", now))
            .OrderBy(d => CatalogueText.OrderOf(d.Group)).ThenBy(d => d.Group, StringComparer.Ordinal).ThenBy(d => d.SortOrder).ThenBy(d => d.Key, StringComparer.Ordinal).ToList();
        var groups = found.GroupBy(d => d.Group).Select(g => new GroupRow(g.Key, CatalogueText.NameOf(g.Key), g.Count())).ToList();
        var inGroup = search.Group is null ? found : found.FindAll(d => d.Group == search.Group);
        var page = inGroup.Skip(search.Cursor is null ? 0 : inGroup.FindIndex(d => d.Key == search.Cursor) + 1).Take(PageSize).ToList();
        var isLast = page.Count == 0 || page[^1] == inGroup[^1];
        var may = await permissions.CanAsync(ChangeService.Permission, ct);
        var last = await LastAsync([.. page.Select(d => d.Key)], facts, company, ct);
        var rows = page.Select(d =>
        {
            var value = resolver.Find(d.Key, place, now);
            return Row(d, value.Value, value.Source, value.LockedBy) with
            {
                CanChange = may && explain.MayChange(d, asked, value.LockedBy), LastChange = last.GetValueOrDefault(d.Key),
                NextChange = ExplainValue.NextChange(resolver, d.Key, place, now),
            };
        }).ToList();
        if (isLast && !search.OwnValuesOnly)
        {
            rows.AddRange(CatalogueText.FixedRules.Where(r => Fits(r.Name.Ar, r.Name.En, r.Effect.Ar, r.Effect.En)).Select(r => new SettingRow(r.Key, r.Name, r.Effect, "", true)));
        }

        return new SettingRows(rows, groups, isLast ? null : page[^1].Key);
    }

    public static SettingRow Row(Definition d, JsonElement value, SettingLevel source, SettingLevel? lockedBy)
    {
        ArgumentNullException.ThrowIfNull(d);
        return new SettingRow(d.Key, d.Name, d.Effect, d.Group, false)
        {
            CatalogueId = d.CatalogueId, Kind = d.Kind, Shape = new ShapeRow(d.Shape.Unit, [.. d.Shape.Choices.Select(c => new ChoiceRow(c.Value, new Text2(c.NameAr, c.NameEn)))]),
            // The default of a list is empty. Its items are in the detail.
            Value = d.Kind == SettingKind.List ? null : value, Source = source, LockedBy = lockedBy, ChangeableBy = d.ChangeableBy,
        };
    }

    private static bool HasOwn(Definition definition, SettingsSnapshot snapshot, AskedPlace asked, string scope, DateTime now)
    {
        var table = asked.Level == SettingLevel.Company ? snapshot.Company.Values : snapshot.Platform.Values;
        return table.InForce(new Slot(definition.Key, asked.Level, scope), now)?.Value is not null;
    }

    /// <summary>Who saved something last about each setting, at one of the levels that count here.</summary>
    private async Task<Dictionary<string, LastChange>> LastAsync(IReadOnlyCollection<string> keys, CompanyFacts facts, CompanyRecord? company, CancellationToken ct)
    {
        await using var above = scopes.CreateAsyncScope();
        var edits = await above.ServiceProvider.GetRequiredService<PlatformSettingsContext>().Values.AsNoTracking()
            .Where(v => keys.Contains(v.Key) && (v.Level == SettingLevel.Platform || (v.Level == SettingLevel.Market && v.ScopeId == facts.MarketCode)))
            .Select(v => new Edit(v.Key, v.ChangedAt, v.ChangedBy)).ToListAsync(ct);
        if (company is not null)
        {
            await using var inside = scopes.CreateAsyncScope();
            inside.ServiceProvider.GetRequiredService<CallContext>().Enter(company.Place);
            edits.AddRange(await inside.ServiceProvider.GetRequiredService<CompanySettingsContext>().Values.AsNoTracking()
                .Where(v => keys.Contains(v.Key) && v.Level == SettingLevel.Company).Select(v => new Edit(v.Key, v.ChangedAt, v.ChangedBy)).ToListAsync(ct));
        }

        var last = edits.GroupBy(e => e.Key).Select(g => g.MaxBy(e => e.At)!).ToList();
        var people = new Dictionary<RecordId, string?>();
        foreach (var person in last.Select(e => e.By).OfType<RecordId>().Distinct())
        {
            people[person] = await names.FindAsync(person, ct);
        }

        return last.ToDictionary(e => e.Key, e => new LastChange(e.At, e.By is { } by ? people[by] : null));
    }

    private sealed record Edit(string Key, DateTime At, RecordId? By);
}
