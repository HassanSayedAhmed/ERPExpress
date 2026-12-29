using System.Net.Http.Json;
using System.Text.Json;
using Erp.Access.Data.Platform;
using Erp.Configuration.Changes;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Migrator;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Erp.TestKits;

/// <summary>
/// The free tests of a module (FR-091). A module with a feature or a setting has one class that inherits this one, and the
/// architecture tests check that. The tests read the settings.json: a new row needs no new test, only a probe.
/// </summary>
public abstract class ModuleManifestTests(TestDatabase db)
{
    /// <summary>As in the settings.json.</summary>
    protected abstract string ModuleCode { get; }

    /// <summary>One for each setting that is not the switch of a feature.</summary>
    protected abstract IReadOnlyDictionary<string, SettingProbe> Probes { get; }

    /// <summary>Writes a record in a company. Needed when the module has a route that reads.</summary>
    protected virtual Task AddDataAsync(IModuleBench bench, string company) => Task.CompletedTask;

    [Fact]
    public async Task Every_feature_works_on_disappears_off_comes_back_with_its_data_and_shows_locked()
    {
        var bench = await ModuleBench.StartAsync(db);
        Assert.Empty(await ModuleChecks.FeaturesAsync(bench, bench.Manifests.Single(m => m.Module.Code == ModuleCode), AddDataAsync));
    }

    [Fact]
    public async Task Every_setting_loads_refuses_what_is_wrong_and_who_may_not_and_changes_the_product()
    {
        var bench = await ModuleBench.StartAsync(db);
        Assert.Empty(await ModuleChecks.SettingsAsync(bench, bench.Manifests.Single(m => m.Module.Code == ModuleCode), Probes));
    }
}

/// <summary>The real services, the real database and the real API, for <see cref="ModuleChecks"/>.</summary>
public sealed class ModuleBench : IModuleBench
{
    private const string Reason = "تجربة من الاختبارات";

    private readonly TestDatabase _db;
    private readonly TestApi _api;
    private readonly Browser _browser;
    private readonly RecordId _person;

    private ModuleBench(TestDatabase db, TestApi api, Browser browser, RecordId person)
    {
        (_db, _api, _browser, _person) = (db, api, browser, person);
        Manifests = [.. db.Services.GetServices<ManifestSource>().Select(s => s.Manifest)];
    }

    public IReadOnlyCollection<ModuleManifest> Manifests { get; }

    /// <summary>One person signs in and is then a member of every company of the test.</summary>
    public static async Task<ModuleBench> StartAsync(TestDatabase db)
    {
        ArgumentNullException.ThrowIfNull(db);
        var user = db.User(TestDatabase.Volt);
        var api = await db.StartApiAsync();
        await using var scope = db.Services.CreateAsyncScope();
        var person = await scope.ServiceProvider.GetRequiredService<PeopleContext>().Users.Where(u => u.Email == user.Login).Select(u => u.Id).SingleAsync();
        return new ModuleBench(db, api, await api.SignInAsync(user), person);
    }

    public async Task AddCompanyAsync(string company)
    {
        var tenant = await _db.AddCompanyAsync(company);
        await using var scope = _db.Services.CreateAsyncScope();
        var people = scope.ServiceProvider.GetRequiredService<PeopleContext>();
        people.Memberships.Add(new Membership { UserId = _person, TenantId = tenant, State = MembershipState.Active });
        await people.SaveChangesAsync();
    }

    public Task<string?> ChangeAsync(BenchPerson person, string company, IReadOnlyDictionary<string, JsonElement> values) =>
        ChangeAsync(person, company, [.. values.Select(v => new ChangeItem(ChangeOp.SetValue, v.Key, LevelOf(v.Key)) { Value = v.Value })]);

    public async Task<string?> TurnOptionAsync(BenchPerson person, string company, string list, string code, bool on)
    {
        await using var scope = await _db.InAsync(company);
        var view = (await scope.ServiceProvider.GetRequiredService<ISettings>().CurrentAsync()).View;
        var id = view.AllOptions(list).SingleOrDefault(o => o.Code == code)?.Id ?? new RecordId(1);
        return await ChangeAsync(person, company, [new ChangeItem(on ? ChangeOp.OptionOn : ChangeOp.OptionOff, list, LevelOf(list)) { OptionId = id }]);
    }

    public async Task<JsonElement> ValueAsync(string company, string key)
    {
        await using var scope = await _db.InAsync(company);
        return (await scope.ServiceProvider.GetRequiredService<ISettings>().ExplainAsync(key)).InForce.Value;
    }

    public async Task<IReadOnlyList<string>> OptionsAsync(string company, string list)
    {
        await using var scope = await _db.InAsync(company);
        return [.. (await scope.ServiceProvider.GetRequiredService<ISettings>().GetOptionsAsync(list)).Select(o => o.Code)];
    }

    public async Task<AccessAnswer> AccessAsync(string company, string feature)
    {
        await using var scope = await _db.InAsync(company, userId: _person);
        return await scope.ServiceProvider.GetRequiredService<IFeatureAccess>().FindAsync(feature);
    }

    public async Task<BenchAnswer> CallAsync(string company, string method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path) { Content = body is null ? null : JsonContent.Create(body) };
        request.Headers.Add("X-Tenant", company);
        var answer = await _browser.SendAsync(request);
        return new BenchAnswer(answer.Status, answer.Code, answer.Body.GetRawText());
    }

    public void Move(TimeSpan time) => _db.Clock.Add(time);

    private async Task<string?> ChangeAsync(BenchPerson person, string company, IReadOnlyList<ChangeItem> items)
    {
        var where = person switch
        {
            BenchPerson.Admin => TestDatabase.PlatformCompany,
            BenchPerson.OfCompany => company,
            _ => TestDatabase.Neighbour,
        };
        var byPlace = items.GroupBy(i => i.Level >= SettingLevel.Company).OrderBy(g => g.Key);
        try
        {
            foreach (var part in byPlace)
            {
                var input = new ChangeInput(
                    [.. part.Select(i => i.Level == SettingLevel.Market ? i with { ScopeId = "eg" } : i)], part.Key ? await _db.TenantIdAsync(company) : null);
                string token;
                await using (var scope = await _db.InAsync(where, userId: _person))
                {
                    token = (await scope.ServiceProvider.GetRequiredService<ChangeService>().PreviewAsync(input)).PreviewToken;
                }

                await using (var scope = await _db.InAsync(where, userId: _person))
                {
                    await scope.ServiceProvider.GetRequiredService<ChangeService>().SaveAsync(token, Reason);
                }
            }
        }
        catch (DomainException refusal)
        {
            return refusal.Code.Code;
        }

        // The API is another process with its own memory. This is the check that it makes every 10 seconds.
        await _api.Services.GetRequiredService<SettingsCache>().CheckAsync();
        return null;
    }

    private SettingLevel LevelOf(string key)
    {
        var levels = Manifests.SelectMany(m => m.Settings.Cast<CatalogueItem>().Concat(m.Lists)).Single(i => i.Key == key).Levels;
        return levels[0] <= SettingLevel.Company && levels[^1] >= SettingLevel.Company ? SettingLevel.Company
            : levels[0] > SettingLevel.Company ? levels[0]
            : levels[^1];
    }
}
