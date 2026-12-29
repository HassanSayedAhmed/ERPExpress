using System.Net.Http.Json;
using Erp.Configuration.Access;
using Erp.Configuration.Contracts;
using Erp.Configuration.Contracts.Manifest;
using Erp.Configuration.Resolution;
using Erp.Platform.Context;
using Erp.Tenancy.Data;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using static Erp.Configuration.IntegrationTests.Asking;

namespace Erp.Configuration.IntegrationTests;

/// <summary>T219: the seven lines of settings-resolution §4, and the late save of a form (ST-140).</summary>
public sealed class AccessTests(TestDatabase db)
{
    private const string Feature = SampleSettings.NotesFeature;
    private const string Notes = "/api/app/sample-notes";
    private static readonly SettingKey<ClosedStyle> Style = new("feature.closed_style");
    private static readonly SettingKey<Limit> LateSave = new("feature.late_save_minutes");

    private Person Admin => new(db);

    [Theory]
    // on, shown locked, account closed, unpaid, role, the answer, the reason
    [InlineData(false, false, false, false, RoleReach.Full, FeatureState.Hidden, AccessReason.FeatureOff)]
    [InlineData(false, true, false, false, RoleReach.Full, FeatureState.ShownLocked, AccessReason.FeatureOff)]
    [InlineData(false, true, true, true, RoleReach.Nothing, FeatureState.ShownLocked, AccessReason.FeatureOff)]
    [InlineData(true, false, true, true, RoleReach.Full, FeatureState.ReadOnly, AccessReason.AccountClosed)]
    [InlineData(true, false, false, true, RoleReach.Full, FeatureState.ReadOnly, AccessReason.ServiceUnpaid)]
    [InlineData(true, false, false, false, RoleReach.Nothing, FeatureState.Hidden, AccessReason.RoleRefuses)]
    [InlineData(true, false, false, false, RoleReach.ViewOnly, FeatureState.ReadOnly, AccessReason.RoleViewsOnly)]
    [InlineData(true, true, false, false, RoleReach.Full, FeatureState.Open, AccessReason.None)]
    // A role makes it less, never more (FR-024).
    [InlineData(true, false, true, false, RoleReach.Nothing, FeatureState.Hidden, AccessReason.RoleRefuses)]
    [InlineData(true, false, false, true, RoleReach.ViewOnly, FeatureState.ReadOnly, AccessReason.ServiceUnpaid)]
    public async Task The_first_line_that_applies_decides(bool on, bool showLocked, bool closed, bool unpaid, RoleReach role, FeatureState state, AccessReason reason)
    {
        var name = $"line-{(on ? 1 : 0)}{(showLocked ? 1 : 0)}{(closed ? 1 : 0)}{(unpaid ? 1 : 0)}{(int)role}";
        var company = await db.AddCompanyAsync(name);
        await Admin.SetAsync(SampleSettings.Enabled, SettingLevel.Company, on, company);
        await Admin.SetAsync(Style, SettingLevel.Company, showLocked ? ClosedStyle.ShownLocked : ClosedStyle.Hidden, company);
        await using (var tenancy = db.Services.CreateAsyncScope())
        {
            var tenants = tenancy.ServiceProvider.GetRequiredService<TenancyContext>();
            (await tenants.Tenants.SingleAsync(t => t.Id == company)).Status = closed ? TenantStatus.Closed : TenantStatus.Active;
            await tenants.SaveChangesAsync();
        }

        await using var services = db.NewServices(s =>
        {
            s.Replace(ServiceDescriptor.Singleton<IRoleReach>(new Role(role)));
            s.Replace(ServiceDescriptor.Singleton<IServicePayments>(new Payments(unpaid)));
        }).BuildServiceProvider();
        await using var scope = await db.InAsync(name, services);
        var access = scope.ServiceProvider.GetRequiredService<IFeatureAccess>();
        Assert.Equal(new AccessAnswer(state, reason), await access.FindAsync(Feature));
        if (state == FeatureState.ReadOnly)
        {
            await access.NeedAsync(Feature, toWrite: false);
            await RefusedAsync(SettingErrors.FeatureReadOnly, () => access.NeedAsync(Feature, toWrite: true).AsTask());
        }
    }

    [Fact]
    public async Task A_part_closes_with_the_feature_above_it_and_the_settings_screens_never_close()
    {
        var company = await db.AddCompanyAsync("tree");
        await using var scope = await db.InAsync("tree");
        var access = scope.ServiceProvider.GetRequiredService<IFeatureAccess>();
        // Its own switch is on by default, and the module above it is off.
        Assert.True(await scope.ServiceProvider.GetRequiredService<ISettings>().GetAsync(SampleSettings.Notes));
        Assert.Equal(FeatureState.Hidden, (await access.FindAsync(Feature)).State);
        Assert.Equal(FeatureState.Open, (await access.FindAsync("configuration")).State);
        await Admin.SetAsync(SampleSettings.Enabled, SettingLevel.Company, true, company);
        Assert.Equal(FeatureState.Open, (await access.FindAsync(Feature)).State);
    }

    [Fact]
    public async Task A_form_that_was_open_is_saved_for_15_minutes_after_the_service_closes()
    {
        var volt = await db.TenantIdAsync(TestDatabase.Volt);
        var api = await db.StartApiAsync();
        var browser = await api.SignInAsync(db.User(TestDatabase.Volt));
        browser.Company = TestDatabase.Volt;
        async Task SwitchAsync(bool on)
        {
            await Admin.SetAsync(SampleSettings.Enabled, SettingLevel.Company, on, volt);
            await api.Services.GetRequiredService<SettingsCache>().CheckAsync();
        }

        async Task<Answer> SaveAsync(string? opened)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, Notes) { Content = JsonContent.Create(new { text = "شغل مفتوح" }) };
            if (opened is not null)
            {
                request.Headers.Add(FormTimes.Header, opened);
            }

            return await browser.SendAsync(request);
        }

        await SwitchAsync(true);
        db.Clock.Add(TimeSpan.FromMinutes(1));
        var opened = Opened(await browser.GetAsync(Notes));
        db.Clock.Add(TimeSpan.FromMinutes(1));
        await SwitchAsync(false);

        Assert.Equal((404, "feature_unavailable"), Said(await SaveAsync(null)));
        Assert.Equal((404, "feature_unavailable"), Said(await SaveAsync(opened + "x")));
        db.Clock.Add(TimeSpan.FromMinutes(14));
        Assert.Equal(200, (await SaveAsync(opened)).Status);
        // It saves the form, and does not open the screen again.
        Assert.Equal(404, (await browser.GetAsync(Notes)).Status);
        db.Clock.Add(TimeSpan.FromMinutes(2));
        Assert.Equal((404, "feature_unavailable"), Said(await SaveAsync(opened)));

        // The time is a setting: the same form is saved with 30 minutes.
        await Admin.SetAsync(LateSave, SettingLevel.Platform, new Limit(30));
        try
        {
            await api.Services.GetRequiredService<SettingsCache>().CheckAsync();
            Assert.Equal(200, (await SaveAsync(opened)).Status);
        }
        finally
        {
            await Admin.SetAsync(LateSave, SettingLevel.Platform, new Limit(15));
        }
    }

    [Fact]
    public async Task The_opening_time_works_only_for_the_same_person_in_the_same_company()
    {
        await using var scope = await db.InAsync(TestDatabase.Volt, userId: new Kernel.Ids.RecordId(501));
        await using var person = await db.InAsync(TestDatabase.Volt, userId: new Kernel.Ids.RecordId(502));
        await using var company = await db.InAsync(TestDatabase.Neighbour, userId: new Kernel.Ids.RecordId(501));
        var times = db.Services.GetRequiredService<FormTimes>();
        var before = db.Clock.UtcNow;
        var text = times.Make(Call(scope));
        Assert.InRange(times.Read(text, Call(scope))!.Value, before, db.Clock.UtcNow);
        Assert.Null(times.Read(text, Call(person)));
        Assert.Null(times.Read(text, Call(company)));
    }

    [Fact]
    public async Task The_screens_get_what_is_open_and_only_the_settings_that_are_for_them()
    {
        var company = await db.TenantIdAsync(TestDatabase.StyleCorner);
        await Admin.SetAsync(SampleSettings.Enabled, SettingLevel.Company, true, company);
        var api = await db.StartApiAsync();
        var browser = await api.SignInAsync(db.User(TestDatabase.StyleCorner));
        Assert.Equal("company_needed", (await browser.GetAsync("/api/app/config")).Code);
        browser.Company = TestDatabase.StyleCorner;
        var answer = await browser.GetAsync("/api/app/config");
        Assert.Equal(200, answer.Status);
        Assert.Equal(answer.Raw.Headers.GetValues("X-Config-Version").Single(), answer.Body.GetProperty("configVersion").GetString());
        Assert.Equal("open", answer.Body.GetProperty("features").GetProperty(Feature).GetString());
        var settings = answer.Body.GetProperty("settings");
        Assert.Equal(5, settings.GetProperty(SampleSettings.MaxNotes.Key).GetInt32());
        Assert.False(settings.TryGetProperty(SampleSettings.KeepDays.Key, out _));
    }

    private static CallContext Call(AsyncServiceScope scope) => scope.ServiceProvider.GetRequiredService<CallContext>();

    private static string Opened(Answer answer) => answer.Raw.Headers.GetValues(FormTimes.Header).Single();

    private static (int, string?) Said(Answer answer) => (answer.Status, answer.Code);

    private sealed class Role(RoleReach reach) : IRoleReach
    {
        public ValueTask<RoleReach> FindAsync(string feature, CancellationToken ct = default) => ValueTask.FromResult(reach);
    }

    private sealed class Payments(bool isUnpaid) : IServicePayments
    {
        public ValueTask<bool> IsUnpaidAsync(string module, CancellationToken ct = default) => ValueTask.FromResult(isUnpaid);
    }
}
