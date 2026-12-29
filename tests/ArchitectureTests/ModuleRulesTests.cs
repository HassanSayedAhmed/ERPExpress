using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Erp.Kernel.Events;
using Erp.Kernel.Ids;
using Erp.Kernel.Values;
using Erp.Platform;
using Erp.Platform.Data;
using Erp.Platform.Events;
using Erp.Platform.Modules;
using Erp.TestKits;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Erp.ArchitectureTests;

/// <summary>T017 and T005: the rules of module-services §8, and "no personal field in an event" of §3.</summary>
public sealed partial class ModuleRulesTests
{
    [Fact]
    public void Every_module_folder_is_in_the_one_list()
    {
        var folders = Directory.GetDirectories(Path.Combine(Source.Root, "src", "Modules")).Select(Path.GetFileName).Order();
        Assert.Equal(ModuleList.Names.Order(), folders);
        Assert.All(ModuleList.Load(), m => Assert.Contains(m.Name, ModuleList.Names));
    }

    [Fact]
    public void Rule_1_a_module_uses_only_the_contracts_of_another()
    {
        foreach (var project in Directory.GetFiles(Path.Combine(Source.Root, "src", "Modules"), "*.csproj", SearchOption.AllDirectories))
        {
            var name = Path.GetFileNameWithoutExtension(project);
            var used = XDocument.Load(project).Descendants("ProjectReference")
                .Select(r => Path.GetFileNameWithoutExtension(r.Attribute("Include")!.Value.Replace('\\', '/'))).ToList();
            var allowed = name.EndsWith(".Contracts", StringComparison.Ordinal) ? new[] { "Kernel" } : ["Kernel", "Platform"];
            Assert.All(used, u => Assert.True(allowed.Contains(u) || u.EndsWith(".Contracts", StringComparison.Ordinal), $"{name} uses {u}"));
        }

        foreach (var file in new[] { "Kernel/Kernel.csproj", "Platform/Platform.csproj" })
        {
            Assert.DoesNotContain("Modules", File.ReadAllText(Path.Combine(Source.Root, "src", file)), StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Rule_1_a_module_has_its_own_tables_and_no_one_elses()
    {
        var owners = new Dictionary<string, Type>();
        foreach (var context in Contexts())
        {
            using var db = StoreRegistration.ForMigration(context.Type, "Server=none");
            foreach (var entity in db.Model.GetEntityTypes())
            {
                var table = $"{(context.IsCompany ? "company" : "platform")}.{entity.GetSchema()}.{entity.GetTableName()}";
                Assert.True(owners.TryAdd(table, context.Type), $"{table} is in two contexts.");
                Assert.True(entity.ClrType.Assembly == context.Type.Assembly, $"{context.Type.Name} maps {entity.ClrType.FullName}.");
            }
        }
    }

    [Fact]
    public void Rule_2_nothing_lifts_the_company_filter()
    {
        Assert.Empty(Source.With(new Regex(@"IgnoreQueryFilters")));
        Assert.Empty(Source.With(new Regex(@"CompanyFilter\.Name")));
        foreach (var context in Contexts().Where(c => c.IsCompany))
        {
            using var db = StoreRegistration.ForMigration(context.Type, "Server=none");
            Assert.All(db.Model.GetEntityTypes(), e => Assert.Contains(e.GetDeclaredQueryFilters(), f => f.Key == "company"));
        }
    }

    [Fact]
    public void Rule_2_the_cross_company_user_and_new_connections_stay_in_the_base()
    {
        Assert.Empty(Source.With(
            new Regex(@"new SqlConnection\("),
            "src/Platform/Data/StoreSession.cs", "src/Platform/Data/RowSecurity/CrossCompanyReader.cs",
            "src/Hosts/Migrator/DatabaseSet.cs", "src/Hosts/Migrator/DatabaseUpdater.cs"));
        Assert.Empty(Source.With(new Regex(@"\bCrossCompanyReader\b"), "src/Platform/Data/RowSecurity/CrossCompanyReader.cs", "src/Platform/PlatformRegistration.cs", "src/Hosts/Worker/Jobs/Jobs.cs",
            // The settings of every company, for the effect of a change of the platform or a market, and for the versions (010 C-08, C-11).
            "src/Modules/Configuration/Configuration/Resolution/SettingsReaders.cs"));
    }

    [Fact]
    public void Rule_3_a_class_works_in_one_store()
    {
        // The audit log exists in both stores, and writes in the store of the change.
        var both = new[] { "AuditWriter", "SealDayJob" };
        foreach (var type in ModuleList.Names.SelectMany(n => Assembly.Load($"Erp.{n}").GetTypes()).Where(t => !both.Contains(t.Name)))
        {
            var used = type.GetConstructors().SelectMany(c => c.GetParameters()).Select(p => p.ParameterType).ToList();
            var company = used.Any(u => u.IsAssignableTo(typeof(CompanyContext)) || u == typeof(CompanyStore));
            var platform = used.Any(u => u.IsAssignableTo(typeof(PlatformContext)) || u == typeof(PlatformStore));
            Assert.False(company && platform, $"{type.FullName} uses both stores.");
        }

        // A name with three parts reaches another database.
        Assert.Empty(Source.With(new Regex(@"(?i)\b(from|join|into|update)\s+\[?\w+\]?\.\[?\w+\]?\.\[?\w+")));
    }

    /// <summary>A plain string goes as nvarchar, and then a lock on one row becomes a lock on all of them.</summary>
    [Fact]
    public void A_query_that_locks_gives_its_keys_with_SqlCode()
    {
        var plain = new Regex(@"with \([a-z, ]*lock[a-z, ]*\)[^""]*= \{(?!SqlCode\.Of\()[^}]*(?<!\.Value)\}");
        Assert.Matches(plain, """FromSql($"select * from cfg.X with (updlock, holdlock) where Id = {id.Value} and [Key] = {key}")""");
        Assert.Empty(Source.With(plain));
    }

    [Fact]
    public void Rule_4_only_the_clock_service_reads_the_time()
    {
        Assert.Empty(Source.With(ServerClock(), "src/Kernel/Time/IClock.cs"));
    }

    /// <summary>Interfaces that a module does not call. Each needs a reason here, or a stand-in in tests/Kits/ModuleTestKit/StandIns.cs.</summary>
    private static readonly Dictionary<string, string> NotCalledByModules = new()
    {
        ["IModule"] = "the module itself",
        ["IEventListener"] = "the module writes it",
        ["IDailyCompanyJob"] = "the module writes it",
        ["IListSource"] = "the module writes it",
        ["IConfigItemType"] = "the module writes it",
        ["IRuleFacts"] = "the module writes it",
        ["IRuleWords"] = "the module writes it",
        ["IMoneyEvent"] = "the shape of a record",
        ["ICompanyRow"] = "the shape of a record",
        ["IScopedRow"] = "the shape of a record",
        ["IHasConfigTime"] = "the shape of a record",
        ["IHasCustomFields"] = "the shape of a record",
        ["IWrittenOnce"] = "the shape of a record",
        ["INeverChanged"] = "the shape of a record",
        ["IChangeRecorder"] = "the base calls it on each save",
        ["ISessionReader"] = "the base calls it on each request",
        ["ICompanyDoor"] = "the base calls it on each request",
        ["IEmailTransport"] = "the worker calls it",
        ["IModuleAnswers"] = "the module writes it",
        ["ISettingRule"] = "the module writes it",
        ["ISettingsView"] = "the shape of what ISettings and a rule give",
        ["IRoleReach"] = "the access check calls it",
        ["IServicePayments"] = "the access check calls it",
    };

    [Fact]
    public void Rule_5_each_service_has_a_stand_in_for_module_tests()
    {
        var all = new[] { "Kernel", "Platform" }.Concat(ModuleList.Names.Select(n => $"{n}.Contracts"))
            .SelectMany(n => Assembly.Load($"Erp.{n}").GetExportedTypes()).Where(t => t.IsInterface).ToList();
        var without = all.Except(StandIns.Services).Select(t => t.Name).ToList();
        Assert.Empty(without.Except(NotCalledByModules.Keys));
        Assert.Empty(NotCalledByModules.Keys.Except(without)); // A line here that is not needed any more.
    }

    /// <summary>The catalogue refuses the event when it is made. Without this test, that is the first event on a server.</summary>
    [Fact]
    public void No_event_of_a_module_can_hold_personal_data()
    {
        using var services = Services().BuildServiceProvider();
        Assert.NotNull(services.GetRequiredService<EventCatalogue>());
    }

    [Theory]
    [InlineData(typeof(Moved), null)]
    [InlineData(typeof(WithMark), "WithMark.Phone")]
    [InlineData(typeof(WithText), "WithText.Note")]
    [InlineData(typeof(Deep), "Deep.Stops.Note")]
    public void An_event_with_personal_data_is_refused_at_every_depth(Type data, string? refused)
    {
        var fault = Record.Exception(() => new EventCatalogue([new EventType("test.moved", 1, data)], []));
        Assert.Equal(refused is null, fault is null);
        Assert.Contains(refused ?? "", fault?.Message ?? "", StringComparison.Ordinal);
    }

    private sealed record Moved(RecordId Id, [property: NotPersonal] string Code, Money Amount, PartyRef? OtherParty, IReadOnlyList<int> Steps);

    private sealed record WithMark(RecordId Id, [property: Personal] long Phone);

    private sealed record WithText(RecordId Id, string Note);

    private sealed record Deep(RecordId Id, IReadOnlyList<WithText> Stops);

    [Fact]
    public void Each_module_with_code_has_its_own_test_project()
    {
        var solution = File.ReadAllText(Path.Combine(Source.Root, "Erp.slnx"));
        Assert.All(ModuleList.Load(), m => Assert.Contains($"tests/{m.Name}.IntegrationTests/", solution, StringComparison.Ordinal));
        // A project that is not in the solution never runs.
        var projects = Directory.GetFiles(Path.Combine(Source.Root, "tests"), "*Tests.csproj", SearchOption.AllDirectories);
        Assert.All(projects, p => Assert.Contains(Path.GetFileName(p), solution, StringComparison.Ordinal));
    }

    [Fact]
    public void Each_personal_or_secret_field_is_on_a_record_that_the_log_knows()
    {
        foreach (var context in Contexts())
        {
            using var db = StoreRegistration.ForMigration(context.Type, "Server=none");
            foreach (var entity in db.Model.GetEntityTypes().Where(e => e.GetProperties().Any(p => p.IsPersonal() || p.IsSecret())))
            {
                Assert.True(
                    entity.ClrType.GetCustomAttribute<AuditedAttribute>() is not null || entity.ClrType.Name.EndsWith("RecordHistory", StringComparison.Ordinal),
                    $"{entity.ClrType.Name} has marked fields and is not audited.");
            }
        }
    }

    [Fact]
    public void Migrations_match_the_model()
    {
        foreach (var context in Contexts())
        {
            using var db = StoreRegistration.ForMigration(context.Type, "Server=none");
            Assert.False(db.Database.HasPendingModelChanges(), $"Add a migration to {context.Type.Name}.");
        }
    }

    private static List<StoreContextType> Contexts() => [.. Services().Select(s => s.ImplementationInstance).OfType<StoreContextType>()];

    private static ServiceCollection Services()
    {
        var services = new ServiceCollection();
        services.AddErp(new ConfigurationBuilder().Build());
        return services;
    }

    [GeneratedRegex(@"(?i)DateTime(Offset)?\.(Utc)?Now|DateTime\.Today|TimeProvider\.System|\bgetdate\(|\bsys(utc)?datetime(offset)?\(|\bgetutcdate\(|current_timestamp")]
    private static partial Regex ServerClock();
}
