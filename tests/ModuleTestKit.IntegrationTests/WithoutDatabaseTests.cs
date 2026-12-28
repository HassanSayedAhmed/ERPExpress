using Erp.Access.Contracts;
using Erp.Configuration.Contracts;
using Erp.Kernel.Errors;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Kernel.Values;
using Erp.Platform.Context;
using Erp.Platform.Email;
using Erp.Platform.Events;
using Erp.Tenancy.Contracts;
using Erp.TestKits;
using Erp.TestKits.SampleModule;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.ModuleTestKit.IntegrationTests;

/// <summary>The kit alone gives a module everything it calls, on an empty collection of services.</summary>
public sealed class WithoutDatabaseTests
{
    [Fact]
    public async Task Every_service_can_be_made_without_a_database()
    {
        var all = new StandIns();
        await using var services = Build(all);
        await using var scope = services.CreateAsyncScope();
        Assert.All(StandIns.Services, s => Assert.IsAssignableFrom(s, scope.ServiceProvider.GetRequiredService(s)));
    }

    [Fact]
    public async Task Events_and_emails_are_taken_and_the_test_reads_them()
    {
        var all = new StandIns();
        await using var services = Build(all);
        await using var scope = services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<CallContext>().Enter(all.Companies.Add("volt", 7).Place);
        await scope.ServiceProvider.GetRequiredService<IEvents>().PublishAsync(new NewEvent("kit.moved", "box", new RecordId(1), new BoxMoved(3)));
        await scope.ServiceProvider.GetRequiredService<IEmailSender>().QueueAsync(new NewEmail("kit", "a@example.test", "ar", new Text2("أ", "a"), new Text2("ب", "b")));
        await scope.ServiceProvider.GetRequiredService<ISessions>().EndAllAsync(new RecordId(4), "stopped");
        Assert.Equal("kit.moved", Assert.Single(all.Events.Of(7)).Type);
        Assert.Empty(all.Events.Of(8));
        Assert.Equal("a@example.test", Assert.Single(all.Emails.All).To);
        Assert.Equal((new RecordId(4), "stopped"), Assert.Single(all.Sessions.Ended));
    }

    [Fact]
    public async Task The_time_of_the_test_ends_a_grant_and_a_stopped_implementer_has_none()
    {
        var all = new StandIns();
        var (user, now) = (new RecordId(4), all.Clock.UtcNow);
        all.Grants.Add(user, 7, GrantKind.Support, now.AddHours(1), readOnly: true);
        all.Grants.Add(user, 7, GrantKind.Implementer, now.AddHours(3));
        Assert.Equal([GrantKind.Support], (await all.Grants.ValidAsync(user)).Select(g => g.Kind));
        all.Grants.SetImplementer(user);
        Assert.Equal([GrantKind.Implementer, GrantKind.Support], (await all.Grants.ValidAsync(user)).Select(g => g.Kind));
        all.Clock.Add(TimeSpan.FromHours(2));
        Assert.Single(await all.Grants.ValidAsync(user));
        all.Grants.SetImplementer(user, isActive: false);
        Assert.Empty(await all.Grants.ValidAsync(user));
    }

    [Fact]
    public async Task A_test_gives_settings_to_a_module_and_closes_its_feature()
    {
        var all = new StandIns();
        all.Settings.Load(SampleModule.Manifest());
        await using var services = Build(all);
        await using var scope = services.CreateAsyncScope();
        var place = all.Companies.Add("volt", 7).Place;
        scope.ServiceProvider.GetRequiredService<CallContext>().Enter(place);
        var (settings, access) = (scope.ServiceProvider.GetRequiredService<ISettings>(), scope.ServiceProvider.GetRequiredService<IFeatureAccess>());

        Assert.Equal(new Limit(5), await settings.GetAsync(SampleSettings.MaxNotes));
        all.Settings.Set(SampleSettings.MaxNotes, new Limit(2), tenantId: 7);
        Assert.Equal(new Limit(2), await settings.GetAsync(SampleSettings.MaxNotes));
        Assert.Equal(new Limit(5), await settings.GetAsync(SampleSettings.MaxNotes, new SettingPlace { TenantId = 8 }));
        await Assert.ThrowsAsync<KeyNotFoundException>(async () => await settings.GetAsync(new SettingKey<bool>("sample.nobody_gave_this")));

        Assert.Equal(FeatureState.Hidden, (await access.FindAsync(SampleModule.Code)).State);
        all.Settings.Set(SampleSettings.Enabled, true);
        await access.NeedAsync(SampleModule.Code, toWrite: true);
        all.Settings.SetAccess(SampleModule.Code, new AccessAnswer(FeatureState.ReadOnly, AccessReason.ServiceUnpaid));
        await access.NeedAsync(SampleModule.Code, toWrite: false);
        var refusal = await Assert.ThrowsAsync<DomainException>(async () => await access.NeedAsync(SampleModule.Code, toWrite: true));
        Assert.Same(SettingErrors.FeatureReadOnly, refusal.Code);
    }

    [Fact]
    public async Task A_service_that_stays_real_is_not_replaced_and_an_unknown_one_is_refused()
    {
        var clock = new SystemClock();
        await using var services = new ServiceCollection().AddSingleton<IClock>(clock).AddStandIns(new StandIns(), typeof(IClock)).BuildServiceProvider();
        Assert.Same(clock, services.GetRequiredService<IClock>());
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddStandIns(new StandIns(), typeof(ICompanyDoor)));
    }

    private static ServiceProvider Build(StandIns all) =>
        new ServiceCollection().AddEvent<BoxMoved>("kit.moved").AddStandIns(all).BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
}
