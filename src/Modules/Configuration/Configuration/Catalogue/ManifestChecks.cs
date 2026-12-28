using System.Text.Json;
using System.Text.RegularExpressions;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;

namespace Erp.Configuration.Catalogue;

/// <summary>
/// Everything that is wrong in the manifests of a release (C-16). The build runs it as a test, and the loader runs it
/// again before it writes anything.
/// </summary>
public static partial class ManifestChecks
{
    private static readonly JsonElement NoFields = JsonElement.Parse("{}");

    public static IReadOnlyList<string> Find(IReadOnlyCollection<ModuleManifest> manifests)
    {
        ArgumentNullException.ThrowIfNull(manifests);
        var problems = new List<string>();
        var modules = manifests.Select(m => m.Module.Code).ToHashSet(StringComparer.Ordinal);
        var features = manifests.SelectMany(m => m.Features).ToLookup(f => f.Key, StringComparer.Ordinal);
        var settings = manifests.SelectMany(m => m.Settings).ToLookup(s => s.Key, StringComparer.Ordinal);
        var items = manifests.SelectMany(m => m.Settings.Cast<CatalogueItem>().Concat(m.Lists)).ToList();
        var keys = items.Select(i => i.Key).ToHashSet(StringComparer.Ordinal);

        Twice("module", manifests.Select(m => m.Module.Code));
        Twice("feature", manifests.SelectMany(m => m.Features).Select(f => f.Key));
        Twice("setting", items.Select(i => i.Key));
        Twice("route", manifests.SelectMany(m => m.Routes).Select(r => $"{r.Method} {r.Path}"));
        foreach (var manifest in manifests)
        {
            var module = manifest.Module;
            Need(IsWritten(module.NameAr, module.NameEn, module.PurposeAr, module.PurposeEn), $"module {module.Code}: a text is missing");
            foreach (var need in module.Needs)
            {
                Need(modules.Contains(need), $"module {module.Code} needs {need}, which is not a module");
            }

            Need(manifest.Features.Count(f => f.Level == FeatureLevel.Module) <= 1, $"module {module.Code} has more than one feature of the level «module»");
            foreach (var feature in manifest.Features)
            {
                Check(feature);
            }

            foreach (var (kind, name, part) in manifest.Parts)
            {
                Need(part.AlwaysOn != part.Feature is not null, $"{kind} {name}: name one feature, or say alwaysOn");
                Need(part.Feature is null || features.Contains(part.Feature), $"{kind} {name}: there is no feature {part.Feature}");
            }
        }

        foreach (var item in items)
        {
            CheckCommon(item);
            switch (item)
            {
                case SettingItem setting: CheckSetting(setting); break;
                case ListItem list: CheckList(list); break;
            }
        }

        return problems;

        void Need(bool isRight, string problem)
        {
            if (!isRight)
            {
                problems.Add(problem);
            }
        }

        void Twice(string kind, IEnumerable<string> names) =>
            problems.AddRange(names.GroupBy(n => n, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => $"{kind} {g.Key} is there twice"));

        void Check(FeatureItem feature)
        {
            Need(KeyForm().IsMatch(feature.Key), $"feature {feature.Key}: a key has small letters, digits, _ and dots");
            Need(feature.Parent is null || features.Contains(feature.Parent), $"feature {feature.Key}: there is no parent {feature.Parent}");
            Need((feature.Level == FeatureLevel.Module) == feature.Parent is null, $"feature {feature.Key}: only the feature of the module has no parent");
            Need(!(feature.Protected && feature.Switch is not null), $"feature {feature.Key} is protected, so it has no switch");
            Need(
                feature.Switch is null || settings[feature.Switch].Any(s => s.Kind == SettingKind.Switch),
                $"feature {feature.Key}: {feature.Switch} is not a setting of the kind «switch»");
            Need(feature.Level != FeatureLevel.Module || feature.Protected || feature.Switch is not null, $"feature {feature.Key}: a module needs a switch");
            foreach (var need in feature.Needs)
            {
                Need(features.Contains(need) && need != feature.Key, $"feature {feature.Key} needs {need}, which is not another feature");
            }

            var above = new HashSet<string>(StringComparer.Ordinal) { feature.Key };
            for (var parent = feature.Parent; parent is not null && features.Contains(parent); parent = features[parent].First().Parent)
            {
                if (!above.Add(parent))
                {
                    problems.Add($"feature {feature.Key} is above itself");
                    break;
                }
            }
        }

        void CheckCommon(CatalogueItem item)
        {
            Need(KeyForm().IsMatch(item.Key) && item.Key.Contains('.', StringComparison.Ordinal), $"{item.Key}: a key is like module.name, in small letters");
            Need(CatalogueForm().IsMatch(item.CatalogueId), $"{item.Key}: {item.CatalogueId} is not an ST number");
            Need(
                IsWritten(item.Group, item.NameAr, item.NameEn, item.EffectAr, item.EffectEn, item.ExampleAr, item.ExampleEn),
                $"{item.Key}: the group, a name, the effect or the example is missing (FR-002)");
            Need(
                item.Levels.Count > 0 && !item.Levels.Contains(SettingLevel.Default) && item.Levels.Zip(item.Levels.Skip(1)).All(l => l.First <= l.Second),
                $"{item.Key}: write the levels from the most general to the most specific");
            foreach (var need in item.DependsOn)
            {
                Need(keys.Contains(need), $"{item.Key} depends on {need}, which is not a setting");
            }
        }

        void CheckSetting(SettingItem setting)
        {
            Need(setting.Kind != SettingKind.List, $"{setting.Key}: a list goes in «lists»");
            Need(
                setting.Levels.Contains(SettingLevel.Record) == setting.RecordTypes.Count > 0,
                $"{setting.Key}: the level «record» and the record types go together");
            Need(
                setting.ChangeRule != ChangeRule.IncreaseOnly || setting.Kind is SettingKind.Limit or SettingKind.Number,
                $"{setting.Key}: only a number can be «increase only»");
            Need(setting.Kind is not (SettingKind.Choice or SettingKind.MultiChoice) || setting.Value?.Choices.Count > 0, $"{setting.Key}: the choices are missing");
            Need(setting.Kind is not (SettingKind.ObjectValue or SettingKind.Schedule) || setting.Value?.Fields.Count > 0, $"{setting.Key}: the fields are missing");
            if (setting.Kind != SettingKind.List && ValueCheck.Find(setting.Kind, setting.Value ?? new(), setting.Range ?? new(), setting.Default) is { } fault)
            {
                problems.Add($"{setting.Key}: the default is not right. {fault.Message.En}");
            }
        }

        void CheckList(ListItem list)
        {
            Need(!list.Levels.Contains(SettingLevel.Record), $"{list.Key}: a record has no list of its own");
            Twice($"{list.Key}: item", list.Items.Select(i => i.Code));
            Need(!list.MustHaveActive || list.Items.Any(i => !i.StartsOff), $"{list.Key} must have an item that is on");
            foreach (var option in list.Items)
            {
                Need(IsWritten(option.Code, option.NameAr, option.NameEn), $"{list.Key}: an item has no code or no name");
                var fields = option.Fields ?? NoFields;
                if (ValueCheck.FindInFields(fields, list.ItemFields) is { } fault)
                {
                    problems.Add($"{list.Key}, item {option.Code}: {fault.Message.En}");
                }
                else
                {
                    Need(option.StartsOff || list.ItemFields.All(f => !f.Needed || HasValue(fields, f)), $"{list.Key}, item {option.Code}: it starts on and a needed field is empty (FR-062)");
                }
            }
        }
    }

    internal static bool HasValue(JsonElement fields, FieldItem field) =>
        fields.TryGetProperty(field.Name, out var value) && value.ValueKind != JsonValueKind.Null
        && !(value.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(value.GetString()));

    private static bool IsWritten(params string[] texts) => !texts.Any(string.IsNullOrWhiteSpace);

    [GeneratedRegex(@"^[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)*$")]
    private static partial Regex KeyForm();

    [GeneratedRegex(@"^ST-\d{3}$")]
    private static partial Regex CatalogueForm();
}
