using Erp.Configuration.Changes;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T222: the free tests of a module, on the sample module.</summary>
public sealed class SampleManifestTests(TestDatabase db) : ModuleManifestTests(db)
{
    private const string Notes = "/api/app/sample-notes";
    private readonly TestDatabase _db = db;

    protected override string ModuleCode => SampleModule.Code;

    protected override IReadOnlyDictionary<string, SettingProbe> Probes => new Dictionary<string, SettingProbe>
    {
        [SampleSettings.MaxNotes.Key] = new(new Limit(1), async (bench, company) =>
        {
            await bench.ChangeAsync(BenchPerson.Admin, company, new Dictionary<string, System.Text.Json.JsonElement> { [SampleSettings.Enabled.Key] = SettingJson.Write(true) });
            await AddDataAsync(bench, company);
            return (await bench.CallAsync(company, "POST", Notes, new { text = "تانية" })).Status.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }),
        // These two decide together who can confirm an order (R-01).
        [SampleSettings.WhatsApp.Key] = new(false, (_, company) => BrokenRulesAsync(company, SampleSettings.ByHand)),
        [SampleSettings.ByHand.Key] = new(false, (_, company) => BrokenRulesAsync(company, SampleSettings.WhatsApp)),
        // Nothing in the product reads these copies yet. Their own modules bring a real probe.
        [SampleSettings.KeepDays.Key] = Read(new Limit(60), SampleSettings.KeepDays.Key),
        [SampleSettings.MaxAttempts.Key] = Read(new Limit(9), SampleSettings.MaxAttempts.Key),
        [SampleSettings.Tracking.Key] = Read("serial", SampleSettings.Tracking.Key),
    };

    protected override async Task AddDataAsync(IModuleBench bench, string company) => await bench.CallAsync(company, "POST", Notes, new { text = "أول ملحوظة" });

    private static SettingProbe Read(object other, string key) => new(other, async (bench, company) => (await bench.ValueAsync(company, key)).GetRawText());

    private async Task<string> BrokenRulesAsync(string company, SettingKey<bool> other)
    {
        var tenant = await _db.TenantIdAsync(company);
        var preview = await new Person(_db).PreviewAsync(new ChangeInput([ChangeItem.Set(other, SettingLevel.Company, false)], tenant));
        return string.Join(",", preview.BrokenRules.Select(b => b.Rule));
    }
}

/// <summary>The same on the settings of this module itself: ST-002 and ST-140.</summary>
public sealed class ConfigurationManifestTests(TestDatabase db) : ModuleManifestTests(db)
{
    private readonly TestDatabase _db = db;

    protected override string ModuleCode => "configuration";

    protected override IReadOnlyDictionary<string, SettingProbe> Probes => new Dictionary<string, SettingProbe>
    {
        ["feature.closed_style"] = new(ClosedStyle.ShownLocked, async (bench, company) => (await bench.AccessAsync(company, "sample")).State.ToString()),
        ["feature.late_save_minutes"] = new(new Limit(0), async (bench, company) =>
        {
            async Task SwitchAsync(bool on) =>
                await bench.ChangeAsync(BenchPerson.Admin, company, new Dictionary<string, System.Text.Json.JsonElement> { [SampleSettings.Enabled.Key] = SettingJson.Write(on) });
            await SwitchAsync(true);
            bench.Move(TimeSpan.FromMinutes(1));
            var opened = _db.Clock.UtcNow;
            bench.Move(TimeSpan.FromMinutes(1));
            await SwitchAsync(false);
            bench.Move(TimeSpan.FromMinutes(5));
            await using var scope = await _db.InAsync(company);
            scope.ServiceProvider.GetRequiredService<Access.OpenForm>().OpenedAt = opened;
            return (await scope.ServiceProvider.GetRequiredService<IFeatureAccess>().FindAsync(SampleSettings.NotesFeature)).State.ToString();
        }),
    };
}
