using System.Text;
using Erp.Migrator;
using Erp.Tenancy.Data;
using Erp.TestKits;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Tenancy.IntegrationTests;

/// <summary>T023: the platform knows which database is being updated, and which one stopped (data-model "DataStore").</summary>
public sealed class StoreStateTests(TestDatabase database)
{
    [Fact]
    public async Task The_migrator_writes_the_state_of_each_database()
    {
        Assert.Equal((DataStoreState.Active, DataStoreState.Active), await StatesAsync());

        // The dedicated store comes last. Its login is wrong, so its update stops.
        var wrong = new SqlConnectionStringBuilder(database.Settings["Migrator:Company:stylecorner"]) { IntegratedSecurity = false, UserID = "nobody", Password = "wrong" };
        var fault = await Assert.ThrowsAsync<InvalidOperationException>(() => UpdateAsync(TextWriter.Null, wrong.ConnectionString));
        Assert.StartsWith("stylecorner: stopped.", fault.Message, StringComparison.Ordinal);
        Assert.Equal((DataStoreState.Active, DataStoreState.Failed), await StatesAsync());

        var during = new Watcher(this);
        await UpdateAsync(during, null);
        Assert.Equal([(DataStoreState.Updating, DataStoreState.Failed), (DataStoreState.Active, DataStoreState.Updating)], during.Seen);
        Assert.Equal((DataStoreState.Active, DataStoreState.Active), await StatesAsync());
    }

    private Task UpdateAsync(TextWriter output, string? dedicated)
    {
        var settings = new Dictionary<string, string?>(database.Settings);
        settings["Migrator:Company:stylecorner"] = dedicated ?? settings["Migrator:Company:stylecorner"];
        return new DatabaseUpdater(database.NewServices(), new ConfigurationBuilder().AddInMemoryCollection(settings).Build(), output).UpdateAllAsync();
    }

    private async Task<(DataStoreState Shared, DataStoreState Dedicated)> StatesAsync()
    {
        await using var scope = database.Services.CreateAsyncScope();
        var states = await scope.ServiceProvider.GetRequiredService<TenancyContext>().DataStores.AsNoTracking().ToDictionaryAsync(s => s.Name, s => s.State);
        return (states["shared"], states["stylecorner"]);
    }

    /// <summary>Reads the states at the moment when the update of a company store starts.</summary>
    private sealed class Watcher(StoreStateTests test) : TextWriter
    {
        public List<(DataStoreState Shared, DataStoreState Dedicated)> Seen { get; } = [];

        public override Encoding Encoding => Encoding.UTF8;

        public override async Task WriteLineAsync(string? value)
        {
            if (value is "shared: updating" or "stylecorner: updating")
            {
                Seen.Add(await test.StatesAsync());
            }
        }
    }
}
