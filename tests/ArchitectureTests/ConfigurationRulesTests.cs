using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Erp.Api;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Platform;
using Erp.Platform.Modules;
using Erp.TestKits.SampleModule;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FeatureRoutes = Erp.Configuration.Access.FeatureRoutes;

namespace Erp.ArchitectureTests;

/// <summary>
/// T221: the checks that keep "everything is a setting" true (010 C-16). What still waits for another build step is in two short
/// lists beside this file. A line that is not needed any more fails too, so the lists only get shorter.
/// </summary>
public sealed partial class ConfigurationRulesTests
{
    private const string KeysWaiting = "tests/ArchitectureTests/settings-not-loaded-yet.txt";
    private const string RoutesWaiting = "tests/ArchitectureTests/routes-without-feature-yet.txt";
    private const string SchemaFile = "src/Modules/Configuration/Configuration.Contracts/Manifest/" + ManifestSchema.FileName;

    /// <summary>
    /// Research.md, "Catalogue rows whose default is not a value", for rows that are loaded. A key here needs a line there.
    /// </summary>
    private static readonly Dictionary<string, string> DefaultsInResearch = [];

    [Fact]
    public void Every_module_has_a_settings_json_and_all_of_them_together_are_right()
    {
        var manifests = Manifests();
        Assert.Equal(ModuleList.Names.Select(n => n.ToUpperInvariant()), manifests.Select(m => m.Module.Code.ToUpperInvariant()));
        Assert.Empty(ManifestChecks.Find(manifests));
        Assert.Empty(ManifestChecks.Find([.. manifests, ModuleManifest.Read(SampleModule.Manifest())]));
    }

    /// <summary>Each line breaks one thing in the manifest of the sample module, so that a check that stops working is seen.</summary>
    [Theory]
    [InlineData("settings[0].effectAr", "\" \"", "FR-002")]
    [InlineData("settings[0].exampleEn", "\"\"", "FR-002")]
    [InlineData("settings[0].default", "\"yes\"", "the default is not right")]
    [InlineData("settings[3].default", "0", "the default is not right")]
    [InlineData("settings[3].levels", "[]", "write the levels")]
    [InlineData("settings[3].levels", "[\"branch\",\"platform\"]", "write the levels")]
    [InlineData("settings[3].catalogueId", "\"63\"", "is not an ST number")]
    [InlineData("settings[2].dependsOn", "[\"no.such\"]", "which is not a setting")]
    [InlineData("settings[1].key", "\"sample.max_notes\"", "is there twice")]
    [InlineData("features[0].switch", "\"sample.max_notes\"", "is not a setting of the kind")]
    [InlineData("features[0].switch", "null", "a module needs a switch")]
    [InlineData("features[1].parent", "\"sample.notes\"", "is above itself")]
    [InlineData("features[2].needs", "[\"nothing\"]", "which is not another feature")]
    [InlineData("menu[0].feature", "null", "name one feature, or say alwaysOn")]
    [InlineData("reports[0].feature", "null", "name one feature, or say alwaysOn")]
    [InlineData("notifications[0].feature", "\"nothing\"", "there is no feature nothing")]
    [InlineData("recordKinds[0].alwaysOn", "true", "name one feature, or say alwaysOn")]
    [InlineData("routes[0].feature", "null", "name one feature, or say alwaysOn")]
    [InlineData("lists[0].items[0].fields", "{}", "a needed field is empty")]
    [InlineData("module.needs", "[\"nothing\"]", "which is not a module")]
    public void A_mistake_in_a_settings_json_is_found(string where, string value, string problem)
    {
        var file = JsonNode.Parse(SampleModule.Manifest())!;
        var steps = Step().Matches(where).Select(m => m.Value.Trim('[', ']')).ToList();
        var place = steps.SkipLast(1).Aggregate(file, (node, step) => int.TryParse(step, CultureInfo.InvariantCulture, out var i) ? node[i]! : node[step]!);
        if (JsonNode.Parse(value) is { } changed)
        {
            place[steps[^1]] = changed;
        }
        else
        {
            place.AsObject().Remove(steps[^1]);
        }

        Assert.Contains(ManifestChecks.Find([ModuleManifest.Read(file.ToJsonString())]), p => p.Contains(problem, StringComparison.Ordinal));
    }

    [Fact]
    public void A_misspelt_word_or_a_missing_default_in_a_settings_json_is_not_read_at_all()
    {
        var text = SampleModule.Manifest();
        Assert.Throws<JsonException>(() => ModuleManifest.Read(text.Replace("\"changeRule\"", "\"changRule\"", StringComparison.Ordinal)));
        Assert.Throws<JsonException>(() => ModuleManifest.Read(text.Replace("\"kind\": \"limit\", \"default\": 5,", "\"kind\": \"limit\",", StringComparison.Ordinal)));
    }

    [Fact]
    public void The_code_asks_only_for_settings_that_a_settings_json_has()
    {
        var known = Manifests().SelectMany(m => m.Settings.Cast<CatalogueItem>().Concat(m.Lists)).Select(s => s.Key).ToHashSet();
        var asked = Source.Files().SelectMany(f => Key().Matches(f.Code).Select(m => m.Groups[1].Value)).ToHashSet();
        Assert.Contains("feature.closed_style", asked); // Else this test reads the code wrongly.
        SameAsList(KeysWaiting, asked.Where(k => !known.Contains(k)));
    }

    [Fact]
    public void Every_route_belongs_to_a_feature_or_is_always_on()
    {
        var written = Manifests().SelectMany(m => m.Routes).Select(r => FeatureRoutes.Name(r.Method, r.Path)).ToList();
        var app = ApiHost.Create([], b => b.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ServerNumber"] = "1", [SecretKeys.Folder] = Path.Combine(Path.GetTempPath(), "erp-contract-test"),
        }));
        var running = ((IEndpointRouteBuilder)app).DataSources.SelectMany(s => s.Endpoints).OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText!.StartsWith("/api/", StringComparison.Ordinal))
            // A push connection has no method. It belongs to every company, and says only that something changed.
            .SelectMany(e => e.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods.Select(m => FeatureRoutes.Name(m, e.RoutePattern.RawText!)) ?? []).ToHashSet();
        Assert.Superset(written.ToHashSet(StringComparer.Ordinal), running); // Else a route left the code.
        SameAsList(RoutesWaiting, running.Except(written));
    }

    /// <summary>The catalogue file is what the owner agreed to. A row that differs from it is a decision that nobody took.</summary>
    [Fact]
    public void A_loaded_row_says_the_same_as_the_catalogue_file()
    {
        var rows = CatalogueRows();
        Assert.True(rows.Count > 190, "This test reads settings-catalog.md wrongly.");
        var problems = new List<string>();
        foreach (var item in Manifests().SelectMany(m => m.Settings.Cast<CatalogueItem>().Concat(m.Lists)))
        {
            if (!rows.TryGetValue(item.CatalogueId, out var row))
            {
                problems.Add($"{item.Key}: {item.CatalogueId} is not in the catalogue file");
                continue;
            }

            problems.AddRange(Differences(item, row).Select(d => $"{item.Key} ({item.CatalogueId}): {d}"));
        }

        Assert.Empty(problems);
    }

    /// <summary>The comparison itself, on the rows of the file that the test copies of the sample module stand for.</summary>
    [Theory]
    [InlineData("confirmation.whatsapp", "")]
    [InlineData("delivery.max_attempts", "")]
    [InlineData("confirmation.by_hand", "")]
    [InlineData("product.tracking", "")]
    [InlineData("sample.max_notes", "delivery.max_attempts")]
    public void The_comparison_with_the_catalogue_file_sees_a_difference(string key, string readAs)
    {
        var items = ModuleManifest.Read(SampleModule.Manifest()).Settings.ToDictionary(s => s.Key);
        var row = CatalogueRows()[items[readAs.Length > 0 ? readAs : key].CatalogueId];
        Assert.Equal(readAs.Length > 0, Differences(items[key], row).Any());
    }

    [Fact]
    public void A_module_with_a_setting_or_a_switch_answers_the_questions_and_has_the_free_tests()
    {
        var services = new ServiceCollection();
        services.AddErp(new ConfigurationBuilder().Build());
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var answering = scope.ServiceProvider.GetServices<IModuleAnswers>().Select(a => a.Module).ToHashSet();
        foreach (var (name, manifest) in ModuleList.Names.Zip(Manifests()))
        {
            if (manifest.Settings.Count + manifest.Lists.Count == 0 && manifest.Features.All(f => f.Switch is null))
            {
                continue;
            }

            var code = manifest.Module.Code;
            Assert.True(answering.Contains(code), $"{name} has settings and no IModuleAnswers (module-manifest §2).");
            var folder = Path.Combine(Source.Root, "tests", $"{name}.IntegrationTests");
            Assert.True(
                Directory.EnumerateFiles(folder, "*.cs").Select(File.ReadAllText).Any(t => t.Contains(": ModuleManifestTests(", StringComparison.Ordinal)
                    && t.Contains($"ModuleCode => \"{code}\"", StringComparison.Ordinal)),
                $"{name} needs a class in {folder} that inherits ModuleManifestTests (FR-091).");
        }
    }

    /// <summary>With ERP_WRITE_SCHEMA=1 it writes the file.</summary>
    [Fact]
    public void The_schema_file_is_the_one_that_the_shapes_make()
    {
        var file = Path.Combine(Source.Root, SchemaFile);
        if (Environment.GetEnvironmentVariable("ERP_WRITE_SCHEMA") == "1")
        {
            File.WriteAllText(file, ManifestSchema.Make());
        }

        Assert.Equal(ManifestSchema.Make(), File.ReadAllText(file).ReplaceLineEndings("\n"));
    }

    private sealed record CatalogueRow(string Kind, string Default, string Levels, string Who);

    private static IEnumerable<string> Differences(CatalogueItem item, CatalogueRow row)
    {
        var kind = item is SettingItem setting ? setting.Kind : SettingKind.List;
        // «switch + limit» is one row with two keys (C-02).
        var kinds = row.Kind.Replace("each", "", StringComparison.Ordinal).Split('+', StringSplitOptions.TrimEntries).Select(k => k.Split(' ')[0]).ToList();
        if (!kinds.Contains(SettingJson.Write(kind).GetString()!))
        {
            yield return $"the kind is {kind}, and the file says {row.Kind}";
        }

        var who = item.ChangeableBy switch
        {
            SettingOwner.Admin => "الأدمن بس",
            SettingOwner.AdminImplementer => "الأدمن والمنفّذ",
            _ => "الأدمن والحساب",
        };
        if (row.Who != who)
        {
            yield return $"«{who}» may change it, and the file says «{row.Who}»";
        }

        var levels = row.Levels.Split(["→", ","], StringSplitOptions.TrimEntries).Select(LevelOf).ToList();
        if (levels[0] != item.Levels[0] || levels[^1] != item.Levels[^1])
        {
            yield return $"the levels are {item.Levels[0]} to {item.Levels[^1]}, and the file says {row.Levels}";
        }

        if (item is SettingItem value && !SaysTheSame(value, row.Default))
        {
            yield return $"the default is {value.Default}, and the file says {row.Default}";
        }
    }

    private static SettingLevel LevelOf(string text) => text switch
    {
        "platform" => SettingLevel.Platform,
        "market" => SettingLevel.Market,
        "business type" => SettingLevel.BusinessType,
        "profile" => SettingLevel.Profile,
        "company" or "company (default from profile)" => SettingLevel.Company,
        "legal entity" => SettingLevel.LegalEntity,
        "branch" => SettingLevel.Branch,
        _ => SettingLevel.Record,
    };

    private static bool SaysTheSame(SettingItem item, string text)
    {
        if (DefaultsInResearch.TryGetValue(item.Key, out var agreed))
        {
            return JsonElement.DeepEquals(JsonElement.Parse(agreed), item.Default);
        }

        return item.Kind switch
        {
            SettingKind.Switch => text == (item.Default.GetBoolean() ? "on" : "off"),
            SettingKind.Choice => item.Value!.Choices.Single(c => c.Value == item.Default.GetString()) is var choice && (text == choice.NameAr || text == choice.NameEn),
            SettingKind.Limit when item.Default.ValueKind == JsonValueKind.String => text == "من غير حد",
            // The unit is a part of the row: 15 minutes and 15 days are not the same default.
            SettingKind.Limit or SettingKind.Number => Number().Match(text) is { Success: true } m
                && decimal.Parse(m.Groups[1].Value, NumberStyles.Number, CultureInfo.InvariantCulture) == item.Default.GetDecimal()
                && (m.Groups[2].Value.Length == 0 || m.Groups[2].Value.TrimEnd('s') == item.Value?.Unit?.TrimEnd('s')),
            _ => false, // Compare it by hand, and add it to research.md and to the list above.
        };
    }

    private static Dictionary<string, CatalogueRow> CatalogueRows() =>
        File.ReadAllLines(Path.Combine(Source.Root, "specs/010-configuration-engine/settings-catalog.md"))
            .Where(l => l.StartsWith("| ST-", StringComparison.Ordinal))
            .Select(l => l.Trim().Trim('|').Split('|', StringSplitOptions.TrimEntries))
            .ToDictionary(c => c[0], c => new CatalogueRow(c[2], c[3], c[4], c[5]));

    private static List<ModuleManifest> Manifests()
    {
        var services = new ServiceCollection();
        services.AddErp(new ConfigurationBuilder().Build());
        return [.. services.Select(s => s.ImplementationInstance).OfType<ManifestSource>().Select(s => s.Manifest)];
    }

    private static void SameAsList(string list, IEnumerable<string> waiting)
    {
        var listed = File.ReadAllLines(Path.Combine(Source.Root, list)).Where(l => l.Length > 0 && !l.StartsWith('#')).ToList();
        var now = waiting.Order(StringComparer.Ordinal).ToList();
        Assert.True(now.SequenceEqual(listed), $"Correct {list}. Not needed any more: {string.Join(", ", listed.Except(now))}. New: {string.Join(", ", now.Except(listed))}.");
    }

    [GeneratedRegex("""SettingKey<[^=;()]+>(?:\s+\w+\s*=\s*new)?\s*\(\s*"([^"]+)"\s*\)""")]
    private static partial Regex Key();

    [GeneratedRegex(@"\w+|\[\d+\]")]
    private static partial Regex Step();

    [GeneratedRegex(@"^([\d,.]+)(?: ([a-z]+))?")]
    private static partial Regex Number();
}
