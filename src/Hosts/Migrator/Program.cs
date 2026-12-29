using System.Text.Encodings.Web;
using System.Text.Json;
using Erp.Access.SignIn;
using Erp.Configuration.Catalogue;
using Erp.Migrator;
using Erp.Platform;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Migrator                          updates every database, one by one
// Migrator --reset --seed test      a developer's machine: makes the three databases again, with test data
// Migrator --first-admin ...        a new server: the platform's own company and its first admin
var options = new ConfigurationBuilder().AddCommandLine([.. args.Select(a => a is "--reset" or "--first-admin" ? $"{a}=true" : a)]).Build();
var json = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
Console.OutputEncoding = System.Text.Encoding.UTF8;
try
{
    if (options["reset"] == "true")
    {
        await ResetAsync();
    }
    else
    {
        var (services, configuration) = Services(null);
        await new DatabaseUpdater(services, configuration, Console.Out).UpdateAllAsync();
        await LoadSettingsAsync(services);
        if (options["first-admin"] == "true")
        {
            await FirstAdminAsync(services);
        }
    }

    return 0;
}
catch (Exception e) when (e is InvalidOperationException or ArgumentException or Microsoft.Data.SqlClient.SqlException)
{
    await Console.Error.WriteLineAsync(e.Message);
    return 1;
}

async Task ResetAsync()
{
    var root = LocalSettings.FindRoot() ?? throw new InvalidOperationException("--reset runs only inside the repository.");
    var local = LocalSettings.Folder(root);
    Directory.CreateDirectory(local);
    var server = Environment.GetEnvironmentVariable("ERP_SQL") ?? @"Server=(localdb)\ErpExpress;Integrated Security=true";
    var databases = new DatabaseSet(server, LocalSettings.Set is { } set ? $"ErpDev_{set}" : "ErpDev");
    await databases.RecreateAsync();

    var settings = new Dictionary<string, string?>(databases.Settings())
    {
        [SecretKeys.Folder] = Path.Combine(local, "keys"),
        ["AuditSeal:CopyFolder"] = Path.Combine(local, "seals"),
        ["Email:Folder"] = Path.Combine(local, "mail"),
        ["Email:From"] = "erp@example.test",
    };
    await File.WriteAllTextAsync(Path.Combine(local, LocalSettings.FileName), JsonSerializer.Serialize(settings, json));
    var (services, configuration) = Services(settings);
    await new DatabaseUpdater(services, configuration, Console.Out).UpdateAllAsync();
    await LoadSettingsAsync(services);
    if (options["seed"] is not { } seed)
    {
        return;
    }

    if (seed != "test")
    {
        throw new ArgumentException($"There is no starting data with the name {seed}. Use test.");
    }

    await using var provider = services.BuildServiceProvider();
    var users = await new Seeder(provider).SeedTestAsync();
    var file = Path.Combine(local, "test-users.json");
    await File.WriteAllTextAsync(file, JsonSerializer.Serialize(users, json));
    Console.WriteLine($"Test users and their passwords: {file}");
}

// The settings.json of every module goes to the catalogue. A changed default is written out, because it reaches companies (010 C-01).
static async Task LoadSettingsAsync(IServiceCollection services)
{
    await using var provider = services.BuildServiceProvider();
    await using var scope = provider.CreateAsyncScope();
    var report = await scope.ServiceProvider.GetRequiredService<ManifestLoader>().LoadAsync();
    Console.WriteLine($"Settings: {report.Added.Count} added, {report.ChangedDefaults.Count} with a new default, {report.Archived.Count} archived");
    report.Added.ToList().ForEach(k => Console.WriteLine($"  added {k}"));
    report.ChangedDefaults.ToList().ForEach(c => Console.WriteLine($"  new default of {c.Key}: {c.Old} is now {c.New}, for {c.Companies.Count} companies"));
    report.Archived.ToList().ForEach(k => Console.WriteLine($"  archived {k}"));
}

async Task FirstAdminAsync(IServiceCollection services)
{
    string Need(string name) => options[name] ?? throw new ArgumentException($"--first-admin needs --{name}");
    await using var provider = services.BuildServiceProvider();
    var validFor = TimeSpan.FromHours(24);
    var code = await new Seeder(provider).AddFirstAdminAsync(
        new FirstCompany(Need("code"), Need("name-ar"), Need("name-en"), Need("market"), Need("country"), Need("currency"), Need("time-zone")),
        options["store"] ?? DatabaseSet.SharedStore,
        new NewPerson(Need("admin-name"), Need("admin-email"), options["admin-phone"]),
        validFor);
    Console.WriteLine($"Open this link in the admin site within {validFor.TotalHours:0} hours, and set the password: /invitations/{code}");
}

static (IServiceCollection Services, IConfiguration Configuration) Services(IReadOnlyDictionary<string, string?>? settings)
{
    var builder = Host.CreateApplicationBuilder();
    builder.AddLocalSettings();
    builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["ServerNumber"] = "3" });
    if (settings is not null)
    {
        builder.Configuration.AddInMemoryCollection(settings);
    }

    builder.Logging.SetMinimumLevel(LogLevel.Warning);
    builder.Services.AddErp(builder.Configuration);
    builder.Services.AddSecretKeys(builder.Configuration);
    return (builder.Services, builder.Configuration);
}
