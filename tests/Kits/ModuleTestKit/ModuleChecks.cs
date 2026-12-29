using System.Text.Json;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;

namespace Erp.TestKits;

/// <summary>Who tries something in a check.</summary>
public enum BenchPerson
{
    Admin,

    /// <summary>A person of the company itself.</summary>
    OfCompany,

    /// <summary>A person of another company.</summary>
    OfAnother,
}

public sealed record BenchAnswer(int Status, string? Code, string Body);

/// <summary>What the checks need from the product: change a setting, call the API as a person of a company, and ask who may see what.</summary>
public interface IModuleBench
{
    /// <summary>The settings.json of every module that is loaded.</summary>
    IReadOnlyCollection<ModuleManifest> Manifests { get; }

    /// <summary>A new company with nothing changed, and a person who works in it.</summary>
    Task AddCompanyAsync(string company);

    /// <summary>
    /// Changes values at the company level or, for a setting that a company cannot have, at the most specific level that it allows.
    /// Gives the code of the refusal, or null.
    /// </summary>
    Task<string?> ChangeAsync(BenchPerson person, string company, IReadOnlyDictionary<string, JsonElement> values);

    Task<string?> TurnOptionAsync(BenchPerson person, string company, string list, string code, bool on);

    Task<JsonElement> ValueAsync(string company, string key);

    /// <summary>The codes of the items that are on, in order.</summary>
    Task<IReadOnlyList<string>> OptionsAsync(string company, string list);

    Task<AccessAnswer> AccessAsync(string company, string feature);

    Task<BenchAnswer> CallAsync(string company, string method, string path, object? body = null);

    void Move(TimeSpan time);
}

/// <summary>How a test sees that a setting changes what the product does.</summary>
/// <param name="Other">A value that is not the default.</param>
/// <param name="See">What a person sees. It must be another text with the other value.</param>
public sealed record SettingProbe(object Other, Func<IModuleBench, string, Task<string>> See);

/// <summary>
/// The tests that every module gets for free (module-manifest §4, FR-091). They read the settings.json, so a new feature or a
/// new setting is tested from its first day. Each one gives a list of what is wrong, with the name of the feature or the setting.
/// </summary>
public static class ModuleChecks
{
    private const string ClosedStyleKey = "feature.closed_style";
    private const string ScreensRoute = "/api/app/config";

    /// <summary>On, off, on again, and shown locked, for every feature with a switch.</summary>
    /// <param name="bench">The product.</param>
    /// <param name="module">The settings.json of the module.</param>
    /// <param name="addData">Writes a record of the module in a company, so that the check sees data come and go.</param>
    public static async Task<IReadOnlyList<string>> FeaturesAsync(IModuleBench bench, ModuleManifest module, Func<IModuleBench, string, Task> addData)
    {
        ArgumentNullException.ThrowIfNull(bench);
        ArgumentNullException.ThrowIfNull(module);
        ArgumentNullException.ThrowIfNull(addData);
        var problems = new List<string>();
        foreach (var (feature, number) in module.Features.Where(f => f.Switch is not null).Select((f, i) => (f, i)))
        {
            var one = $"{module.Module.Code}-f{number}";
            var other = $"{one}-other";
            var parts = PartsUnder(module, feature.Key);
            var pages = parts.OfType<RouteItem>().Where(r => r.Method == "GET" && !r.Path.Contains('{', StringComparison.Ordinal)).Select(r => r.Path).ToList();
            void Say(string step, string what) => problems.Add($"{feature.Key}, {step}: {what}");
            async Task ChangeAsync(string company, Dictionary<string, object> values)
            {
                if (await bench.ChangeAsync(BenchPerson.Admin, company, values.ToDictionary(v => v.Key, v => SettingJson.Write(v.Value))) is { } refusal)
                {
                    Say("change", $"{string.Join(", ", values.Keys)} was refused with {refusal}");
                }
            }

            async Task<Dictionary<string, string>> ReadAsync(string company, string step)
            {
                var bodies = new Dictionary<string, string>();
                foreach (var page in pages)
                {
                    var answer = await bench.CallAsync(company, "GET", page);
                    bodies[page] = answer.Body;
                    if (answer.Status != 200)
                    {
                        Say(step, $"GET {page} gives {answer.Status} {answer.Code}");
                    }
                }

                return bodies;
            }

            async Task OpenAsync(string company, string step)
            {
                foreach (var key in parts.Select(p => p.Feature!).Append(feature.Key).Distinct())
                {
                    if (await bench.AccessAsync(company, key) is { State: not FeatureState.Open } answer)
                    {
                        Say(step, $"{key} is {answer.State} for {company}");
                    }
                }

                if (await StateOnScreensAsync(bench, company, feature.Key) != "open")
                {
                    Say(step, $"the screens of {company} do not get it");
                }
            }

            async Task ClosedAsync(string step, FeatureState state, string? onScreens, int status, string code)
            {
                foreach (var key in parts.Select(p => p.Feature!).Append(feature.Key).Distinct())
                {
                    if (await bench.AccessAsync(one, key) is var answer && answer.State != state)
                    {
                        Say(step, $"{key} is {answer.State}");
                    }
                }

                if (await StateOnScreensAsync(bench, one, feature.Key) is var shown && shown != onScreens)
                {
                    Say(step, $"the screens get {shown ?? "nothing"}");
                }

                // Every route, also one that writes, and an old link to one record.
                foreach (var route in parts.OfType<RouteItem>())
                {
                    var answer = await bench.CallAsync(one, route.Method, Link(route.Path), route.Method == "GET" ? null : new { });
                    if (answer.Status != status || answer.Code != code)
                    {
                        Say(step, $"{route.Method} {route.Path} gives {answer.Status} {answer.Code}, and not {status} {code}");
                    }
                }
            }

            var allOn = bench.Manifests.SelectMany(m => m.Features).Select(f => f.Switch).OfType<string>().Distinct().ToDictionary(k => k, _ => (object)true);
            var together = ClosesWith(bench.Manifests, feature.Key);
            await bench.AddCompanyAsync(one);
            await bench.AddCompanyAsync(other);
            await ChangeAsync(one, allOn);
            await ChangeAsync(other, allOn);
            var empty = await ReadAsync(one, "on");
            await addData(bench, one);
            await OpenAsync(one, "on");
            var full = await ReadAsync(one, "on");
            if (pages.Count > 0 && pages.All(p => empty[p] == full[p]))
            {
                Say("on", "the data of the test does not show in any route, so this check would see nothing");
            }

            await ChangeAsync(one, together.ToDictionary(k => k, _ => (object)false));
            await ClosedAsync("off", FeatureState.Hidden, null, 404, "feature_unavailable");
            await OpenAsync(other, "off for another company");
            await ReadAsync(other, "off for another company");

            await ChangeAsync(one, new() { [ClosedStyleKey] = ClosedStyle.ShownLocked });
            await ClosedAsync("shown locked", FeatureState.ShownLocked, "shown_locked", 403, "feature_locked");

            await ChangeAsync(one, together.ToDictionary(k => k, _ => (object)true));
            await OpenAsync(one, "on again");
            var again = await ReadAsync(one, "on again");
            foreach (var page in pages.Where(p => again[p] != full[p]))
            {
                Say("on again", $"GET {page} does not give the same data as before");
            }
        }

        return problems;
    }

    /// <summary>
    /// The four checks of a setting: its default loads, a wrong value is refused, a person who may not change it is refused, and
    /// the value changes what the product does. A list has the same four, with its items.
    /// </summary>
    /// <param name="bench">The product.</param>
    /// <param name="module">The settings.json of the module.</param>
    /// <param name="probes">One for each setting. The switch of a feature needs none: <see cref="FeaturesAsync"/> is its check.</param>
    public static async Task<IReadOnlyList<string>> SettingsAsync(IModuleBench bench, ModuleManifest module, IReadOnlyDictionary<string, SettingProbe> probes)
    {
        ArgumentNullException.ThrowIfNull(bench);
        ArgumentNullException.ThrowIfNull(module);
        ArgumentNullException.ThrowIfNull(probes);
        var problems = new List<string>();
        var switches = module.Features.Select(f => f.Switch).ToHashSet();
        foreach (var (setting, number) in module.Settings.Select((s, i) => (s, i)))
        {
            var company = $"{module.Module.Code}-s{number}";
            await bench.AddCompanyAsync(company);
            Task<string?> TryAsync(BenchPerson person, JsonElement value) => bench.ChangeAsync(person, company, new Dictionary<string, JsonElement> { [setting.Key] = value });
            if (await bench.ValueAsync(company, setting.Key) is var loaded && !JsonElement.DeepEquals(loaded, setting.Default))
            {
                problems.Add($"{setting.Key}: a new company has {loaded}, and the default is {setting.Default}");
            }

            foreach (var wrong in WrongValues(setting))
            {
                if (await TryAsync(BenchPerson.Admin, wrong) is not ("value_out_of_range" or "not_valid"))
                {
                    problems.Add($"{setting.Key}: the value {wrong} was not refused");
                }
            }

            if (Stranger(setting) is var (person, code) && await TryAsync(person, setting.Default) is var refusal && refusal != code)
            {
                problems.Add($"{setting.Key}: a person who may not change it got {refusal ?? "no refusal"}, and not {code}");
            }

            if (switches.Contains(setting.Key))
            {
                continue;
            }

            if (!probes.TryGetValue(setting.Key, out var probe))
            {
                problems.Add($"{setting.Key}: add a probe that shows what it changes. A setting that changes nothing may not ship (C-01)");
                continue;
            }

            var before = await probe.See(bench, company);
            if (await TryAsync(BenchPerson.Admin, SettingJson.Write(probe.Other)) is { } stopped)
            {
                problems.Add($"{setting.Key}: the other value was refused with {stopped}");
            }
            else if (await probe.See(bench, company) == before)
            {
                problems.Add($"{setting.Key}: the product does the same with another value");
            }

            if (!AllowsCompany(setting))
            {
                // It was changed for everybody, so it goes back for the next test.
                await TryAsync(BenchPerson.Admin, setting.Default);
            }
        }

        foreach (var (list, number) in module.Lists.Select((l, i) => (l, i)))
        {
            var company = $"{module.Module.Code}-l{number}";
            await bench.AddCompanyAsync(company);
            var starting = list.Items.Where(i => !i.StartsOff).Select(i => i.Code).ToList();
            if (!(await bench.OptionsAsync(company, list.Key)).SequenceEqual(starting))
            {
                problems.Add($"{list.Key}: a new company does not have the starting items");
            }

            if (await bench.TurnOptionAsync(BenchPerson.Admin, company, list.Key, "no_such_item", on: true) != "not_found")
            {
                problems.Add($"{list.Key}: an item that is not there was not refused");
            }

            var (person, code) = Stranger(list);
            if (await bench.TurnOptionAsync(person, company, list.Key, starting[0], on: false) is var refusal && refusal != code)
            {
                problems.Add($"{list.Key}: a person who may not change it got {refusal ?? "no refusal"}, and not {code}");
            }

            if (starting.Count > 1 && AllowsCompany(list))
            {
                await bench.TurnOptionAsync(BenchPerson.Admin, company, list.Key, starting[0], on: false);
                if (!(await bench.OptionsAsync(company, list.Key)).SequenceEqual(starting.Skip(1)))
                {
                    problems.Add($"{list.Key}: {starting[0]} was turned off, and still shows");
                }
            }
        }

        return problems;
    }

    /// <summary>The parts of a feature and of everything below it. They all close with it.</summary>
    private static List<FeaturePart> PartsUnder(ModuleManifest module, string feature)
    {
        var under = Under([module], feature);
        return [.. module.Parts.Select(p => p.Part).Where(p => p.Feature is { } key && under.Contains(key))];
    }

    private static HashSet<string> Under(IReadOnlyCollection<ModuleManifest> manifests, string feature)
    {
        var under = new HashSet<string> { feature };
        while (manifests.SelectMany(m => m.Features).Where(f => f.Parent is { } parent && under.Contains(parent)).Any(f => under.Add(f.Key)))
        {
        }

        return under;
    }

    /// <summary>The switches that close together: the feature, and each other one that needs something that closes (R-03).</summary>
    private static HashSet<string> ClosesWith(IReadOnlyCollection<ModuleManifest> manifests, string feature)
    {
        var closed = Under(manifests, feature);
        var switches = new HashSet<string> { manifests.SelectMany(m => m.Features).Single(f => f.Key == feature).Switch! };
        var roots = manifests.Where(m => m.Features.Any(f => f.Level == FeatureLevel.Module))
            .ToDictionary(m => m.Module.Code, m => m.Features.Single(f => f.Level == FeatureLevel.Module).Key);
        IEnumerable<string> NeedsOf(ModuleManifest m, FeatureItem f) => f.Level != FeatureLevel.Module
            ? f.Needs
            : f.Needs.Concat(m.Module.Needs.Where(roots.ContainsKey).Select(n => roots[n]));
        while (manifests.SelectMany(m => m.Features.Select(f => (Module: m, Feature: f)))
            .FirstOrDefault(x => !closed.Contains(x.Feature.Key) && x.Feature.Switch is not null && NeedsOf(x.Module, x.Feature).Any(closed.Contains)) is { Feature: { } next })
        {
            closed.UnionWith(Under(manifests, next.Key));
            switches.Add(next.Switch!);
        }

        return switches;
    }

    private static async Task<string?> StateOnScreensAsync(IModuleBench bench, string company, string feature)
    {
        using var body = JsonDocument.Parse((await bench.CallAsync(company, "GET", ScreensRoute)).Body);
        return body.RootElement.TryGetProperty("features", out var features) && features.TryGetProperty(feature, out var state) ? state.GetString() : null;
    }

    private static string Link(string path) => System.Text.RegularExpressions.Regex.Replace(path, @"\{[^}]*\}", "1");

    private static (BenchPerson Person, string Code) Stranger(CatalogueItem item) =>
        item.ChangeableBy == SettingOwner.AdminAccount && AllowsCompany(item) ? (BenchPerson.OfAnother, "not_found") : (BenchPerson.OfCompany, "not_allowed_to_change");

    private static bool AllowsCompany(CatalogueItem item) => item.Levels[0] <= SettingLevel.Company && item.Levels[^1] >= SettingLevel.Company;

    private static IEnumerable<JsonElement> WrongValues(SettingItem setting)
    {
        yield return setting.Kind is SettingKind.Switch or SettingKind.Text or SettingKind.Definition or SettingKind.Choice ? SettingJson.Write(7) : SettingJson.Write("no_such_value");
        if (setting.Kind == SettingKind.Choice)
        {
            yield return SettingJson.Write("no_such_value");
        }

        if (setting.Kind is SettingKind.Limit or SettingKind.Number)
        {
            if (setting.Range?.Min is { } min)
            {
                yield return SettingJson.Write(min - 1);
            }

            if (setting.Range?.Max is { } max)
            {
                yield return SettingJson.Write(max + 1);
            }

            if (setting.Range?.AllowUnlimited != true)
            {
                yield return SettingJson.Write(Limit.Unlimited);
            }
        }
    }
}
