using System.Text.Json;
using System.Text.Json.Nodes;
using Erp.Configuration.Catalogue.Data;
using Erp.Configuration.Catalogue.Lists.Data;
using Erp.Configuration.Changes;
using Erp.Configuration.Changes.Data;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Data;
using Erp.Configuration.Resolution;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;

namespace Erp.Configuration.Catalogue;

/// <summary>What a release did to the catalogue.</summary>
public sealed record LoadReport(IReadOnlyList<string> Added, IReadOnlyList<ChangedDefault> ChangedDefaults, IReadOnlyList<string> Archived)
{
    public bool IsEmpty => Added.Count == 0 && ChangedDefaults.Count == 0 && Archived.Count == 0;
}

/// <param name="Key">The setting or the list.</param>
/// <param name="Old">The default of the last release.</param>
/// <param name="New">The default of this one.</param>
/// <param name="Companies">Companies that use the default, because no level has a value of its own.</param>
public sealed record ChangedDefault(string Key, JsonElement Old, JsonElement New, IReadOnlyList<int> Companies);

/// <summary>
/// Brings the settings.json of every module to the catalogue, at each release (C-01). It writes definitions, features and
/// the starting items of lists. It never touches a value or a state that a person set. A key that no module has any more is
/// archived, with its values. It is safe to run again.
/// </summary>
public sealed class ManifestLoader(
    PlatformSettingsContext db, PlatformSettingsReader reader, IEnumerable<ManifestSource> sources, EveryCompany every, IRecordIdMaker ids, IClock clock)
{
    private const string Reason = "إصدار جديد من النظام";

    public async Task<LoadReport> LoadAsync(CancellationToken ct = default)
    {
        var manifests = sources.Select(s => s.Manifest).ToList();
        if (ManifestChecks.Find(manifests) is { Count: > 0 } problems)
        {
            throw new InvalidOperationException($"The settings of this release are not right, and nothing was changed: {string.Join(". ", problems)}.");
        }

        LoadReport? report = null;
        await db.Session.InTransactionAsync(
            async inside =>
            {
                // The lock comes first, so that a change of an admin waits for the release, or the release for the change.
                var version = await VersionRows.LockAsync(db.Versions, inside);
                var before = await reader.ReadAsync(inside);
                var (added, changed, archived) = await WriteDefinitionsAsync(manifests, inside);
                await WriteFeaturesAsync(manifests, inside);
                await WriteListsAsync(manifests, inside);
                var isChanged = db.ChangeTracker.Entries().Any(e => e.Entity != version && e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);
                if (isChanged)
                {
                    version.Version++;
                    await db.SaveChangesAsync(inside);
                }

                report = new LoadReport(added, await WithCompaniesAsync(changed, before, inside), archived);
            },
            ct);
        return report!;
    }

    private async Task<(List<string> Added, List<(string Key, JsonElement Old, JsonElement New)> Changed, List<string> Archived)> WriteDefinitionsAsync(
        IReadOnlyList<ModuleManifest> manifests, CancellationToken ct)
    {
        var known = await db.Definitions.Where(d => d.Origin == SettingOrigin.Module).ToDictionaryAsync(d => d.Key, ct);
        var (added, changed) = (new List<string>(), new List<(string, JsonElement, JsonElement)>());
        var sort = 0;
        foreach (var (module, item) in manifests.SelectMany(m => m.Settings.Cast<CatalogueItem>().Concat(m.Lists).Select(i => (m.Module.Code, i))))
        {
            sort++;
            var standard = item is SettingItem setting ? setting.Default : SettingJson.Write(((ListItem)item).Items.Where(i => !i.StartsOff).Select(i => i.Code));
            if (known.Remove(item.Key, out var row))
            {
                if (row.Status == SettingStatus.Archived)
                {
                    added.Add(item.Key);
                }
                else if (Json(row.DefaultValue!) is var old && !JsonElement.DeepEquals(old, standard))
                {
                    changed.Add((item.Key, old, standard));
                }
            }
            else
            {
                added.Add(item.Key);
                row = new SettingDefinition
                {
                    Key = item.Key, CatalogueId = "", Module = "", Group = "", NameAr = "", NameEn = "", EffectAr = "", EffectEn = "", ExampleAr = "", ExampleEn = "",
                    ValueSchema = "{}", Range = "{}", RecordTypes = "[]", DependsOn = "[]", Origin = SettingOrigin.Module,
                };
                db.Definitions.Add(row);
            }

            Fill(row, module, sort, item, standard);
        }

        // What is left has no module in this release.
        var gone = known.Values.Where(d => d.Status != SettingStatus.Archived).ToList();
        gone.ForEach(d => d.Status = SettingStatus.Archived);
        return (added, changed, [.. gone.Select(d => d.Key)]);
    }

    private static void Fill(SettingDefinition row, string module, int sort, CatalogueItem item, JsonElement standard)
    {
        (row.CatalogueId, row.Module, row.Group, row.SortOrder) = (item.CatalogueId, module, item.Group, sort);
        (row.NameAr, row.NameEn, row.EffectAr, row.EffectEn) = (item.NameAr, item.NameEn, item.EffectAr, item.EffectEn);
        (row.ExampleAr, row.ExampleEn) = (item.ExampleAr, item.ExampleEn);
        var setting = item as SettingItem;
        row.Kind = setting?.Kind ?? SettingKind.List;
        row.DefaultValue = Same(row.DefaultValue, standard);
        row.ValueSchema = Same(row.ValueSchema, SettingJson.Write(setting?.Value ?? new ValueShape()));
        row.Range = Same(row.Range, SettingJson.Write(setting?.Range ?? new ValueRange()));
        row.RecordTypes = Same(row.RecordTypes, SettingJson.Write(setting?.RecordTypes ?? []));
        row.DependsOn = Same(row.DependsOn, SettingJson.Write(item.DependsOn));
        (row.MostGeneralLevel, row.MostSpecificLevel) = (item.Levels[0], item.Levels[^1]);
        row.AllowsLegalEntity = item.Levels.Contains(SettingLevel.LegalEntity);
        (row.ChangeRule, row.ChangeableBy, row.ForScreens) = (setting?.ChangeRule ?? ChangeRule.None, item.ChangeableBy, item.ForScreens);
        row.Status = SettingStatus.Published;
    }

    private async Task WriteFeaturesAsync(IReadOnlyList<ModuleManifest> manifests, CancellationToken ct)
    {
        var known = await db.Features.ToDictionaryAsync(f => f.Key, ct);
        // «needs» of a module is about modules. The access check and R-03 know features only.
        var roots = manifests.ToDictionary(m => m.Module.Code, m => m.Features.SingleOrDefault(f => f.Level == FeatureLevel.Module)?.Key);
        foreach (var (manifest, feature) in manifests.SelectMany(m => m.Features.Select(f => (m, f))))
        {
            if (!known.Remove(feature.Key, out var row))
            {
                row = new FeatureDefinition { Key = feature.Key, Module = "", Needs = "[]" };
                db.Features.Add(row);
            }

            var needs = feature.Level == FeatureLevel.Module ? feature.Needs.Concat(manifest.Module.Needs.Select(n => roots[n]).OfType<string>()).Distinct() : feature.Needs;
            (row.ParentKey, row.Module, row.Level, row.SwitchKey, row.IsProtected) = (feature.Parent, manifest.Module.Code, feature.Level, feature.Switch, feature.Protected);
            row.Needs = Same(row.Needs, SettingJson.Write(needs));
        }

        // Nothing points to a feature by its row: its switch keeps the values.
        db.Features.RemoveRange(known.Values);
    }

    private async Task WriteListsAsync(IReadOnlyList<ModuleManifest> manifests, CancellationToken ct)
    {
        var known = await db.Lists.ToDictionaryAsync(l => l.Key, ct);
        var items = await db.Items.Where(i => i.Level == SettingLevel.Default).ToDictionaryAsync(i => (i.ListKey, i.Code), ct);
        var orders = await db.ItemStates.Where(s => s.Level == SettingLevel.Default).ToDictionaryAsync(s => s.ItemId, s => s.SortOrder, ct);
        var now = Times.Stored(clock.UtcNow);
        var (changeId, added) = (ids.Next(), new List<ChangedItem>());
        foreach (var list in manifests.SelectMany(m => m.Lists))
        {
            if (!known.TryGetValue(list.Key, out var row))
            {
                row = new OptionList { Key = list.Key, ItemSchema = "[]" };
                db.Lists.Add(row);
            }

            (row.MustHaveActive, row.AllowsAdding) = (list.MustHaveActive, list.AllowsAdding);
            row.ItemSchema = Same(row.ItemSchema, SettingJson.Write(list.ItemFields));
            var last = items.Values.Where(i => i.ListKey == list.Key).Max(i => orders.GetValueOrDefault(i.Id)) ?? 0;
            foreach (var option in list.Items)
            {
                var fields = option.Fields is { } given ? given : JsonElement.Parse("{}");
                if (items.TryGetValue((list.Key, option.Code), out var item))
                {
                    // A company or the admin renames an item in its state, so the name of the release is free to change.
                    (item.NameAr, item.NameEn) = (option.NameAr, option.NameEn);
                    item.Fields = WithNew(item.Fields, fields);
                    continue;
                }

                item = new PlatformOptionItem
                {
                    Id = ids.Next(), ListKey = list.Key, Level = SettingLevel.Default, ScopeId = "", Code = option.Code, NameAr = option.NameAr, NameEn = option.NameEn,
                    Fields = fields.GetRawText(), IsBuiltIn = true, CreatedByChangeId = changeId,
                };
                db.Items.Add(item);
                // The first state is a row like any other, at the level of the default. So an item that comes later has a start too.
                db.ItemStates.Add(new PlatformOptionState
                {
                    Id = ids.Next(), ItemId = item.Id, Level = SettingLevel.Default, ScopeId = "", State = option.StartsOff ? OptionStatus.Off : OptionStatus.On,
                    SortOrder = ++last, EffectiveFrom = now, ChangeId = changeId,
                });
                added.Add(new ChangedItem(option.StartsOff ? ChangeOp.OptionOff : ChangeOp.OptionOn, list.Key, SettingLevel.Default, "", null, item.Id, null, null, null));
            }
        }

        if (added.Count > 0)
        {
            db.Changes.Add(new PlatformSettingChange
            {
                Id = changeId, ActorKind = ChangeActor.System, Reason = Reason, EffectiveFrom = now, Items = SettingJson.Write(added).GetRawText(), State = ChangeState.Applied,
            });
        }
    }

    private async Task<List<ChangedDefault>> WithCompaniesAsync(List<(string Key, JsonElement Old, JsonElement New)> changed, PlatformSettings before, CancellationToken ct)
    {
        if (changed.Count == 0)
        {
            return [];
        }

        var now = clock.UtcNow;
        var companies = await every.ReadAsync(ct);
        return
        [
            .. changed.Select(c => new ChangedDefault(c.Key, c.Old, c.New,
            [
                .. companies.Where(e => new Resolver(before, e.Own, e.Facts).Find(c.Key, SettingPlace.Platform, now).Source == SettingLevel.Default).Select(e => e.Facts.TenantId!.Value),
            ])),
        ];
    }

    /// <summary>The fields of an item can be edited by the admin, so a release only adds the ones that are not there yet.</summary>
    private static string WithNew(string there, JsonElement release)
    {
        var fields = JsonNode.Parse(there)!.AsObject();
        var missing = release.EnumerateObject().Where(p => !fields.ContainsKey(p.Name)).ToList();
        missing.ForEach(p => fields[p.Name] = JsonNode.Parse(p.Value.GetRawText()));
        return missing.Count == 0 ? there : fields.ToJsonString();
    }

    /// <summary>The database writes JSON in its own way. The same value must not look like a change.</summary>
    private static string Same(string? there, JsonElement value) => there is not null && JsonElement.DeepEquals(Json(there), value) ? there : value.GetRawText();

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
