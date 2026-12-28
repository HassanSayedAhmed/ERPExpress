using System.Text.Json.Nodes;
using Erp.Configuration.Catalogue;
using Erp.Configuration.Changes;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.TestKits;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T206: what a release does to the catalogue. «later» is a module that comes with a release.</summary>
public sealed class ManifestLoadTests(TestDatabase db)
{
    private static readonly SettingKey<Limit> First = new("later.first");
    private static readonly SettingKey<Limit> Second = new("later.second");
    private const string List = "later.reasons";

    [Fact]
    public async Task A_release_adds_a_setting_with_its_default()
    {
        await using var one = Release(Setting(First, 3));
        await TestDatabase.LoadManifestsAsync(one);
        await using var two = Release(Setting(First, 3), Setting(Second, 8));
        var report = await TestDatabase.LoadManifestsAsync(two);
        Assert.Equal([Second.Key], report.Added);
        Assert.Empty(report.ChangedDefaults);
        Assert.Equal(new Limit(8), await db.ValueAsync(TestDatabase.Volt, Second, two));
    }

    [Fact]
    public async Task A_new_default_never_overwrites_a_value_that_the_admin_set_and_is_listed_with_the_companies_it_reaches()
    {
        var own = await db.AddCompanyAsync("own-value");
        await using var one = Release(Setting(First, 3));
        await TestDatabase.LoadManifestsAsync(one);
        await new Person(db, services: one).SetAsync(First, SettingLevel.Company, new Limit(5), own);

        await using var two = Release(Setting(First, 4));
        var report = await TestDatabase.LoadManifestsAsync(two);

        var changed = Assert.Single(report.ChangedDefaults);
        Assert.Equal((First.Key, "3", "4"), (changed.Key, changed.Old.GetRawText(), changed.New.GetRawText()));
        Assert.DoesNotContain(own, changed.Companies);
        Assert.Contains(await db.TenantIdAsync(TestDatabase.Volt), changed.Companies);
        Assert.Contains(await db.TenantIdAsync(TestDatabase.StyleCorner), changed.Companies);
        Assert.Equal(new Limit(5), await db.ValueAsync("own-value", First, two));
        Assert.Equal(new Limit(4), await db.ValueAsync(TestDatabase.Volt, First, two));
    }

    [Fact]
    public async Task The_same_release_again_changes_nothing()
    {
        await using var release = Release(Setting(First, 3));
        await TestDatabase.LoadManifestsAsync(release);
        var version = await VersionAsync();
        Assert.True((await TestDatabase.LoadManifestsAsync(release)).IsEmpty);
        Assert.Equal(version, await VersionAsync());
    }

    [Fact]
    public async Task A_setting_that_leaves_is_archived_with_its_values_and_can_come_back()
    {
        var company = await db.AddCompanyAsync("comes-back");
        await using var with = Release(Setting(First, 3));
        await TestDatabase.LoadManifestsAsync(with);
        await new Person(db, services: with).SetAsync(First, SettingLevel.Company, new Limit(7), company);

        await using var without = Release();
        Assert.Contains(First.Key, (await TestDatabase.LoadManifestsAsync(without)).Archived);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => db.ValueAsync("comes-back", First, without));

        await using var again = Release(Setting(First, 3));
        await TestDatabase.LoadManifestsAsync(again);
        Assert.Equal(new Limit(7), await db.ValueAsync("comes-back", First, again));
    }

    [Fact]
    public async Task A_release_adds_an_item_to_a_list_and_keeps_what_the_admin_turned_off()
    {
        await using var one = Release(ListOf("lost", "late"));
        await TestDatabase.LoadManifestsAsync(one);
        var late = (await db.OptionsAsync(TestDatabase.Volt, List, one)).Single(o => o.Code == "late");
        await new Person(db, services: one).ChangeAsync(new ChangeInput([new ChangeItem(ChangeOp.OptionOff, List, SettingLevel.Platform) { OptionId = late.Id }]));

        await using var two = Release(ListOf("lost", "late", "broken"));
        await TestDatabase.LoadManifestsAsync(two);
        Assert.Equal(["lost", "broken"], (await db.OptionsAsync(TestDatabase.Volt, List, two)).Select(o => o.Code));
    }

    [Fact]
    public async Task A_wrong_manifest_stops_the_release_says_everything_that_is_wrong_and_saves_nothing()
    {
        await using var good = Release();
        await TestDatabase.LoadManifestsAsync(good);
        var version = await VersionAsync();

        var outOfRange = Setting(First, 0);
        var noText = Setting(Second, 3);
        noText["effectAr"] = " ";
        await using var wrong = Release(outOfRange, noText);
        var fault = await Assert.ThrowsAsync<InvalidOperationException>(() => TestDatabase.LoadManifestsAsync(wrong));
        Assert.Contains(First.Key, fault.Message, StringComparison.Ordinal);
        Assert.Contains(Second.Key, fault.Message, StringComparison.Ordinal);
        Assert.Equal(version, await VersionAsync());
    }

    private Task<long> VersionAsync() => db.CountAsync("select Version from plat.ConfigVersion");

    /// <summary>The services of a server with this release. Without parts, the module «later» is not in it.</summary>
    private ServiceProvider Release(params JsonObject[] parts) => db.NewServices(s =>
    {
        s.AddSingleton<IModuleAnswers, LaterAnswers>();
        if (parts.Length > 0)
        {
            var manifest = new JsonObject
            {
                ["module"] = new JsonObject { ["code"] = "later", ["nameAr"] = "خدمة جاية", ["nameEn"] = "Later", ["purposeAr"] = "للاختبار", ["purposeEn"] = "For a test" },
                ["settings"] = new JsonArray([.. parts.Where(p => p.ContainsKey("kind"))]),
                ["lists"] = new JsonArray([.. parts.Where(p => !p.ContainsKey("kind"))]),
            };
            s.AddSingleton(new ManifestSource("later", manifest.ToJsonString()));
        }
    }).BuildServiceProvider();

    private static JsonObject Setting(SettingKey<Limit> key, int value)
    {
        var setting = Texts(key.Key);
        setting["kind"] = "limit";
        setting["default"] = value;
        setting["range"] = new JsonObject { ["min"] = 1 };
        return setting;
    }

    private static JsonObject ListOf(params string[] codes)
    {
        var list = Texts(List);
        list["mustHaveActive"] = true;
        list["items"] = new JsonArray([.. codes.Select(c => new JsonObject { ["code"] = c, ["nameAr"] = c, ["nameEn"] = c })]);
        return list;
    }

    private static JsonObject Texts(string key) => new()
    {
        ["key"] = key, ["catalogueId"] = "ST-950", ["group"] = "للاختبار", ["nameAr"] = "اسم", ["nameEn"] = "Name", ["effectAr"] = "أثر", ["effectEn"] = "Effect",
        ["exampleAr"] = "مثال", ["exampleEn"] = "Example", ["levels"] = new JsonArray("platform", "company"), ["changeableBy"] = "admin",
    };

    private sealed class LaterAnswers : IModuleAnswers
    {
        public string Module => "later";

        public Task<Impact> ImpactAsync(ImpactQuestion question, CancellationToken ct) => Task.FromResult(Impact.None);

        public Task<IReadOnlyList<OpenWork>> OpenWorkAsync(string feature, IReadOnlyCollection<int> tenantIds, CancellationToken ct) => Task.FromResult<IReadOnlyList<OpenWork>>([]);

        public Task<int> OptionUseAsync(string listKey, Kernel.Ids.RecordId optionId, CancellationToken ct) => Task.FromResult(0);
    }
}
