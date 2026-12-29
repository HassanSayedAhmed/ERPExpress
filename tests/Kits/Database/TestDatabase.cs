using System.Security.Cryptography;
using Erp.Api;
using Erp.Audit.Jobs;
using Erp.Configuration.Catalogue;
using Erp.Customization.Contracts;
using Erp.Kernel.Ids;
using Erp.Kernel.Time;
using Erp.Migrator;
using Erp.Platform;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Data.RowSecurity;
using Erp.Tenancy.Data;
using Erp.TestKits.SampleModule;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Erp.TestKits;

/// <summary>
/// A real SQL Server for one test project (T-27): the platform store, the shared store and one dedicated store, made by
/// the same migrator and with the same limited users as on a server. It is deleted at the end.
/// ERP_SQL gives another server. The default is the LocalDB instance ErpExpress.
/// </summary>
public sealed class TestDatabase : IAsyncLifetime
{
    /// <summary>In the shared store, like <see cref="Neighbour"/>.</summary>
    public const string Volt = "volt";

    /// <summary>In its own database.</summary>
    public const string StyleCorner = "stylecorner";

    /// <summary>A second company in the same database and tables as فولت: the hard case for the walls.</summary>
    public const string Neighbour = "neighbour";

    public const string PlatformCompany = "platform";

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "erp-tests", Guid.NewGuid().ToString("N"));
    private readonly DatabaseSet _databases = new(
        Environment.GetEnvironmentVariable("ERP_SQL") ?? @"Server=(localdb)\ErpExpress;Integrated Security=true;Connect Timeout=60",
        $"ErpTest_{RandomNumberGenerator.GetHexString(8)}");

    private readonly List<IAsyncDisposable> _open = [];
    private ServiceProvider? _services;

    public TestClock Clock { get; } = new();

    public TestPermissions Permissions { get; } = new();

    public IReadOnlyDictionary<string, string?> Settings { get; private set; } = new Dictionary<string, string?>();

    public IReadOnlyList<TestUser> Users { get; private set; } = [];

    public IServiceProvider Services => _services!;

    public string SealFolder => Path.Combine(_folder, "seals");

    /// <summary>Each email that was sent is a file here.</summary>
    public string MailFolder => Path.Combine(_folder, "mail");

    public async ValueTask InitializeAsync()
    {
        await _databases.RecreateAsync();
        Settings = new Dictionary<string, string?>(_databases.Settings())
        {
            ["ServerNumber"] = "9",
            [SecretKeys.Folder] = Path.Combine(_folder, "keys"),
            [$"{SealSettings.Section}:{nameof(SealSettings.CopyFolder)}"] = SealFolder,
            ["SignIn:CallsPerMinute"] = "10000",
            ["Email:Folder"] = MailFolder,
            ["Email:From"] = "erp@example.test",
        };
        // The migrator does not know the sample module: its table is made by hand, and its settings load as those of a module.
        await new DatabaseUpdater(ServicesWithoutSample(), new ConfigurationBuilder().AddInMemoryCollection(Settings).Build(), TextWriter.Null).UpdateAllAsync();
        foreach (var store in _databases.CompanyDatabases.Keys)
        {
            await using var admin = await AsAdminAsync(store);
            await admin.BuildTablesAsync((CompanyContext)StoreRegistration.ForMigration(typeof(SampleContext), "Server=none"));
        }

        _services = NewServices().BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        await LoadManifestsAsync(_services);
        Users = await new Seeder(_services).SeedTestAsync();
        await AddCompanyAsync(Neighbour);
    }

    /// <summary>The services of the app. A test can replace some of them.</summary>
    public IServiceCollection NewServices(Action<IServiceCollection>? change = null)
    {
        var services = ServicesWithoutSample();
        AddSample(services);
        change?.Invoke(services);
        return services;
    }

    /// <summary>A release: brings the settings.json of every module in these services to the catalogue.</summary>
    public static async Task<LoadReport> LoadManifestsAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<ManifestLoader>().LoadAsync();
    }

    private static void AddSample(IServiceCollection services) => new SampleModule.SampleModule().AddServices(services, new ConfigurationBuilder().Build());

    private ServiceCollection ServicesWithoutSample()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(Settings).Build();
        var services = new ServiceCollection();
        services.AddLogging(l => l.SetMinimumLevel(LogLevel.Critical));
        services.AddSingleton<IConfiguration>(configuration);
        services.AddErp(configuration);
        services.AddSecretKeys(configuration);
        AddTestParts(services);
        return services;
    }

    /// <summary>A scope that is already in a company, as a job would have it.</summary>
    public async Task<AsyncServiceScope> InAsync(string company, IServiceProvider? services = null, RecordId? userId = null, bool readOnly = false)
    {
        var scope = (services ?? Services).CreateAsyncScope();
        var found = await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindAsync(company);
        var call = scope.ServiceProvider.GetRequiredService<CallContext>();
        if (userId is { } user)
        {
            call.SetPerson(new CallPerson(user, new RecordId(1)));
        }

        call.Enter(found!.Place, userId is null ? ActorKind.System : ActorKind.User, readOnly: readOnly);
        return scope;
    }

    public async Task<int> TenantIdAsync(string company)
    {
        await using var scope = Services.CreateAsyncScope();
        return (await scope.ServiceProvider.GetRequiredService<ICompanyDirectory>().FindAsync(company))!.Place.TenantId;
    }

    public TestUser User(string company) => Users.Single(u => u.Company == company);

    /// <summary>The real API in memory.</summary>
    public async Task<TestApi> StartApiAsync(Action<IEndpointRouteBuilder>? more = null, Action<IServiceCollection>? change = null)
    {
        var app = ApiHost.Create(
            [],
            builder =>
            {
                builder.Environment.EnvironmentName = Environments.Production;
                builder.Configuration.AddInMemoryCollection(Settings);
                builder.Logging.SetMinimumLevel(LogLevel.Critical);
                builder.WebHost.UseTestServer();
                AddTestParts(builder.Services);
                AddSample(builder.Services);
                change?.Invoke(builder.Services);
            },
            routes =>
            {
                new SampleModule.SampleModule().MapEndpoints(routes);
                more?.Invoke(routes);
            });
        await app.StartAsync();
        _open.Add(app);
        return new TestApi(app.GetTestServer(), Clock);
    }

    /// <summary>A connection of the app's own limited user, for SQL written by hand.</summary>
    public Task<SqlConnection> AsAppAsync(string store) => OpenAsync(Settings[store == "platform" ? "Stores:Platform" : $"Stores:Company:{store}"]!);

    /// <summary>A connection of the administrator, to look at what is really there.</summary>
    public Task<SqlConnection> AsAdminAsync(string store) => OpenAsync(Settings[store == "platform" ? "Migrator:Platform" : $"Migrator:Company:{store}"]!);

    public async ValueTask DisposeAsync()
    {
        foreach (var item in _open)
        {
            await item.DisposeAsync();
        }

        if (_services is not null)
        {
            await _services.DisposeAsync();
        }

        SqlConnection.ClearAllPools();
        await _databases.DropAsync();
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private void AddTestParts(IServiceCollection services)
    {
        services.Replace(ServiceDescriptor.Singleton<IClock>(Clock));
        services.Replace(ServiceDescriptor.Scoped<IPermissions>(_ => Permissions));
        services.AddScoped<IConfigItemType, NoteType>();
    }

    /// <summary>One more company in the shared store, for a test that needs settings of its own.</summary>
    public async Task<int> AddCompanyAsync(string code, string market = "eg")
    {
        await using var scope = Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TenancyContext>();
        var company = new Tenant
        {
            Code = code, NameAr = code == Neighbour ? "الجيران" : code, NameEn = code == Neighbour ? "Neighbour" : code, MarketCode = market, Country = "EG",
            BaseCurrency = "EGP", TimeZone = "Africa/Cairo", DefaultLanguage = "ar", Status = TenantStatus.Active,
            DataStoreId = (await db.DataStores.SingleAsync(s => s.Name == DatabaseSet.SharedStore)).Id,
        };
        await db.Tenants.AddAsync(company);
        await db.SaveChangesAsync();
        return company.Id;
    }

    private static async Task<SqlConnection> OpenAsync(string connection)
    {
        var db = new SqlConnection(connection);
        await db.OpenAsync();
        return db;
    }
}

public static class SqlByHand
{
    /// <summary>Makes the tables of a test's own context, with the wall and the rights that the migrator gives.</summary>
    public static async Task BuildTablesAsync(this SqlConnection admin, CompanyContext db)
    {
        ArgumentNullException.ThrowIfNull(db);
        var first = db.Model.GetEntityTypes().First();
        if (await admin.AskAsync($"select object_id('{first.GetSchema()}.{first.GetTableName()}')") is not DBNull)
        {
            return;
        }

        foreach (var part in db.Database.GenerateCreateScript().ReplaceLineEndings("\n").Split("GO\n", StringSplitOptions.RemoveEmptyEntries).Where(p => p.Trim().Length > 0))
        {
            await admin.AskAsync(part);
        }

        await CompanyWall.BuildAsync(admin, [db], isCompany: true, CancellationToken.None);
    }

    public static async Task<object?> AskAsync(this SqlConnection db, string sql)
    {
        ArgumentNullException.ThrowIfNull(db);
        await using var command = db.CreateCommand();
#pragma warning disable CA2100 // This is a test.
        command.CommandText = sql;
#pragma warning restore CA2100
        return await command.ExecuteScalarAsync();
    }

    /// <summary>What the app does when it opens a connection for a company.</summary>
    public static Task EnterAsync(this SqlConnection db, int tenantId) =>
        db.AskAsync($"exec sys.sp_set_session_context N'TenantId', {tenantId}, 1");
}
