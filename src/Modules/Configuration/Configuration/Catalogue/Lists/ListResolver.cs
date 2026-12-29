using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Values;

namespace Erp.Configuration.Catalogue.Lists;

/// <summary>
/// Puts a list together item by item across the levels (C-06): everything from above, and the place's own items. A lower
/// level can turn an item off, rename it or move it, unless a level above locked it. No level copies the list, so an item
/// that the admin adds tomorrow reaches every company.
/// </summary>
public static class ListResolver
{
    /// <summary>All items in order, also the ones that are off or archived.</summary>
    public static IReadOnlyList<Option> Combine(
        PlatformSettings platform, CompanySettings company, CompanyFacts facts, string listKey, SettingPlace place, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(platform);
        ArgumentNullException.ThrowIfNull(company);
        if (!platform.Lists.TryGetValue(listKey, out var list))
        {
            throw new KeyNotFoundException($"The list «{listKey}» is not in the catalogue. Is its module loaded, and did the Migrator run?");
        }

        var resolver = new Resolver(platform, company, facts);
        var definition = platform.Define(listKey);
        // The first state of a built-in item is a row of the level "default", so that a release can add items later.
        var levels = new List<(SettingLevel Level, string Scope)> { (SettingLevel.Default, "") };
        for (var level = SettingLevel.Platform; level < SettingLevel.Record; level++)
        {
            if (definition.Allows(level) && resolver.ScopeOf(level, place, at) is { } scope)
            {
                levels.Add((level, scope));
            }
        }

        var found = new List<(Option Option, int Sort)>();
        foreach (var item in platform.Items[listKey].Concat(company.Items[listKey]))
        {
            // An item of another market or of another branch is not here.
            if (levels.Contains((item.Level, item.ScopeId)) && Find(platform, company, list, item, levels, at) is { } option)
            {
                found.Add(option);
            }
        }

        return [.. found.OrderBy(f => f.Sort).ThenBy(f => f.Option.Id).Select(f => f.Option)];
    }

    /// <summary>The needed fields that an item leaves empty. It cannot be on until there are none (FR-062).</summary>
    public static IReadOnlyList<string> Missing(ListFacts list, JsonElement fields)
    {
        ArgumentNullException.ThrowIfNull(list);
        return [.. list.Fields.Where(f => f.Needed && !ManifestChecks.HasValue(fields, f)).Select(f => f.Name)];
    }

    private static (Option Option, int Sort)? Find(
        PlatformSettings platform, CompanySettings company, ListFacts list, ItemFacts item, List<(SettingLevel Level, string Scope)> levels, DateTime at)
    {
        var (status, sort, nameAr, nameEn) = (OptionStatus.Off, int.MaxValue, item.Name.Ar, item.Name.En);
        var isKnown = false;
        foreach (var (level, scope) in levels)
        {
            var states = level >= SettingLevel.Company ? company.ItemStates : platform.ItemStates;
            if (states.InForce(Slot.Of(item.Id, level, scope), at) is not { } state)
            {
                continue;
            }

            isKnown = true;
            (status, sort, nameAr, nameEn) = (state.Status ?? status, state.SortOrder ?? sort, state.NameAr ?? nameAr, state.NameEn ?? nameEn);
            if (state.IsLocked)
            {
                break;
            }
        }

        // An item gets its first state together with itself. Without one at this time, it was not there yet.
        return isKnown
            ? (new Option(item.Id, item.Code, new Text2(nameAr, nameEn), status, item.Level, item.Fields, Missing(list, item.Fields)), sort)
            : null;
    }
}
