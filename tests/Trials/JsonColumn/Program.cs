// Trial 3 (T011, T-16): the native JSON type with EF Core 10, on a real server.
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

var server = args.FirstOrDefault() ?? @"(localdb)\ErpExpress";
await using var db = new Trial($"Server={server};Database=ErpTrial_Json;Integrated Security=true;TrustServerCertificate=true");
await db.Database.EnsureDeletedAsync();
await db.Database.EnsureCreatedAsync();
try
{
    db.AddRange(Enumerable.Range(1, 1000).Select(i => new Doc { Id = i, Custom = JsonSerializer.Serialize(new { registry = $"س.ت {i}", limit = i * 1.5m }) }));
    await db.SaveChangesAsync();
    db.ChangeTracker.Clear();
    Console.WriteLine("column type: " + await db.Database.SqlQuery<string>($"select t.name as Value from sys.columns c join sys.types t on t.user_type_id = c.user_type_id where c.object_id = object_id('Docs') and c.name = 'Custom'").SingleAsync());
    var one = await db.Docs.SingleAsync(d => d.Id == 7);
    Console.WriteLine("read back: " + one.Custom);
    one.Custom = one.Custom.Replace("س.ت 7", "س.ت 7777", StringComparison.Ordinal);
    await db.SaveChangesAsync();
    db.ChangeTracker.Clear();
    Console.WriteLine("query inside: " + await db.Docs.FromSql($"select * from Docs where json_value(Custom, '$.registry') = {"س.ت 7777"}").CountAsync());
    try
    {
        await db.Database.ExecuteSqlAsync($"insert Docs (Id, Custom) values (9999, 'not json')");
        Console.WriteLine("bad JSON: ACCEPTED");
    }
    catch (Microsoft.Data.SqlClient.SqlException e) { Console.WriteLine("bad JSON refused: " + e.Number); }
}
finally { await db.Database.EnsureDeletedAsync(); }

internal sealed class Trial(string connection) : DbContext
{
    public DbSet<Doc> Docs => Set<Doc>();
    protected override void OnConfiguring(DbContextOptionsBuilder o) => o.UseSqlServer(connection, s => s.UseCompatibilityLevel(170));
    protected override void OnModelCreating(ModelBuilder b) => b.Entity<Doc>(e => { e.Property(d => d.Id).ValueGeneratedNever(); e.Property(d => d.Custom).HasColumnType("json"); });
}

internal sealed class Doc { public long Id { get; set; } public string Custom { get; set; } = "{}"; }
