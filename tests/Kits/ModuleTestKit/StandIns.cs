using Erp.Access.Contracts;
using Erp.Configuration.Contracts;
using Erp.Customization.Contracts;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Email;
using Erp.Platform.Events;
using Erp.Platform.Http;
using Erp.Tenancy.Contracts;
using Erp.Workspace.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Erp.TestKits;

/// <summary>
/// What the stand-ins hold, for one test. A test fills it before the call, and reads after it what the module did.
/// </summary>
public sealed class StandIns
{
    private const int ServerNumber = 10;

    /// <summary>Every service that has a stand-in, and how to make it. A new service gets a line here (module-services §8, rule 5).</summary>
    private static readonly Dictionary<Type, Func<IServiceProvider, StandIns, object>> Makers = new()
    {
        [typeof(IClock)] = (_, all) => all.Clock,
        [typeof(IRecordIdMaker)] = (_, all) => all.Ids,
        [typeof(IPermissions)] = (_, all) => all.Permissions,
        [typeof(ICompanyDirectory)] = (_, all) => all.Companies,
        [typeof(IPersonNames)] = (_, all) => all.People,
        [typeof(IConfigVersion)] = (_, all) => all.ConfigVersion,
        [typeof(IAuditLog)] = (p, all) => new StandInAuditLog(all.Audit, p.GetRequiredService<CallContext>()),
        [typeof(IEvents)] = (p, all) => new StandInEvents(
            all, p.GetRequiredService<EventCatalogue>(), p.GetRequiredService<CallContext>(), p.GetRequiredService<CompanyStore>()),
        [typeof(IEmailSender)] = (p, all) => new StandInEmailSender(all, p.GetRequiredService<PlatformStore>()),
        [typeof(ISessions)] = (_, all) => all.Sessions,
        [typeof(IAccessGrants)] = (_, all) => all.Grants,
        [typeof(IConfigItems)] = (p, all) => new StandInConfigItems(
            all, p.GetServices<IConfigItemType>(), p.GetRequiredService<CallContext>()),
        [typeof(ISettings)] = (p, all) => new StandInSettings(all.Settings, p.GetRequiredService<CallContext>(), all.Clock),
        [typeof(IFeatureAccess)] = (p, all) => new StandInFeatureAccess(all.Settings, p.GetRequiredService<CallContext>()),
        [typeof(ILists)] = (p, all) => new StandInLists(all.Lists, p.GetRequiredService<IPermissions>()),
    };

    public StandIns()
    {
        Ids = new RecordIdMaker(Clock, ServerNumber);
        Grants = new StandInGrants(this);
    }

    public static IReadOnlyCollection<Type> Services => Makers.Keys;

    /// <summary>
    /// False: the test has no database, so there is no transaction to be in, and events and emails are taken without one.
    /// True: they refuse a call outside a transaction, as the real ones do.
    /// </summary>
    public bool HasDatabase { get; init; }

    /// <summary>Give the clock of <c>TestDatabase</c> when the test has one, so that both move together.</summary>
    public TestClock Clock
    {
        get;
        init
        {
            field = value;
            Ids = new RecordIdMaker(value, ServerNumber);
        }
    } = new();

    public TestPermissions Permissions { get; init; } = new();

    /// <summary>The real one: it needs only a clock.</summary>
    public IRecordIdMaker Ids { get; private init; }

    public StandInCompanies Companies { get; } = new();

    public StandInPeople People { get; } = new();

    public StandInConfigVersion ConfigVersion { get; } = new();

    public AuditLines Audit { get; } = new();

    public PublishedEvents Events { get; } = new();

    public QueuedEmails Emails { get; } = new();

    public StandInSessions Sessions { get; } = new();

    public StandInGrants Grants { get; }

    public StoredItems Items { get; } = new();

    public GivenLists Lists { get; } = new();

    public GivenSettings Settings { get; } = new();

    internal static object Make(Type service, IServiceProvider provider, StandIns all) => Makers[service](provider, all);
}

public static class StandInRegistration
{
    /// <summary>
    /// Puts the stand-ins in the place of the services, and what they need themselves. It works on an empty collection, for
    /// a test without a database, and on the services of <c>TestDatabase.NewServices</c>.
    /// </summary>
    /// <param name="services">The services of the test.</param>
    /// <param name="all">What the stand-ins hold.</param>
    /// <param name="real">The services that stay real, such as those of the module that the test is about.</param>
    public static IServiceCollection AddStandIns(this IServiceCollection services, StandIns all, params Type[] real)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(all);
        if (real.FirstOrDefault(r => !StandIns.Services.Contains(r)) is { } unknown)
        {
            throw new ArgumentException($"{unknown.Name} has no stand-in, so it is real already.", nameof(real));
        }

        services.AddOptions<StoreSettings>();
        services.TryAddScoped<CallContext>();
        services.TryAddScoped<StoreGuard>();
        services.TryAddScoped<PlatformStore>();
        services.TryAddScoped<CompanyStore>();
        services.TryAddSingleton<EventCatalogue>();
        foreach (var service in StandIns.Services.Except(real))
        {
            // The clock and the ids are asked for by services that live as long as the program.
            var isShared = service == typeof(IClock) || service == typeof(IRecordIdMaker) || service == typeof(IConfigVersion);
            services.RemoveAll(service);
            services.Add(new ServiceDescriptor(service, p => StandIns.Make(service, p, all), isShared ? ServiceLifetime.Singleton : ServiceLifetime.Scoped));
        }

        return services;
    }
}
