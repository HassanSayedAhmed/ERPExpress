using Erp.Kernel.Time;
using Erp.Platform.Auditing;
using Erp.Platform.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Platform.Data;

/// <summary>One EF context of a module, for the migrator and for the tests that check every table.</summary>
public sealed record StoreContextType(Type Type, bool IsCompany);

public static class StoreRegistration
{
    /// <summary>SQL Server 2025. It gives the native JSON type (T-16).</summary>
    public const int CompatibilityLevel = 170;

    public static IServiceCollection AddPlatformContext<T>(this IServiceCollection services) where T : PlatformContext =>
        services.AddContext<T, PlatformStore>(isCompany: false);

    public static IServiceCollection AddCompanyContext<T>(this IServiceCollection services) where T : CompanyContext =>
        services.AddContext<T, CompanyStore>(isCompany: true);

    private static IServiceCollection AddContext<T, TStore>(this IServiceCollection services, bool isCompany)
        where T : StoreContext
        where TStore : StoreSession
    {
        services.AddSingleton(new StoreContextType(typeof(T), isCompany));
        return services.AddScoped(provider =>
        {
            var session = provider.GetRequiredService<TStore>();
            var options = Options<T>().UseSqlServer(session.Connection, Sql<T>)
                .AddInterceptors(new StoreConnectionInterceptor(session))
                .UseApplicationServiceProvider(provider)
                .Options;
            var parts = new StoreServices(
                session, provider.GetRequiredService<CallContext>(), provider.GetRequiredService<IClock>(),
                provider.GetRequiredService<IChangeRecorder>);
            return (T)Activator.CreateInstance(typeof(T), options, parts)!;
        });
    }

    /// <summary>A context with its own connection, to update a database.</summary>
    public static StoreContext ForMigration(Type type, string connection)
    {
        var builder = (DbContextOptionsBuilder)Activator.CreateInstance(typeof(DbContextOptionsBuilder<>).MakeGenericType(type))!;
        builder.UseSqlServer(connection, sql => sql.UseCompatibilityLevel(CompatibilityLevel).CommandTimeout(300).MigrationsHistoryTable($"Migrations_{type.Name}", "dbo"));
        return (StoreContext)Activator.CreateInstance(type, builder.Options, null)!;
    }

    private static DbContextOptionsBuilder<T> Options<T>() where T : DbContext => new();

    private static void Sql<T>(Microsoft.EntityFrameworkCore.Infrastructure.SqlServerDbContextOptionsBuilder sql) where T : DbContext =>
        sql.UseCompatibilityLevel(CompatibilityLevel).MigrationsHistoryTable($"Migrations_{typeof(T).Name}", "dbo");
}

/// <summary>Lets «dotnet ef migrations add» make a context. It never opens a connection.</summary>
public abstract class MigrationFactory<T> : IDesignTimeDbContextFactory<T> where T : StoreContext
{
    public T CreateDbContext(string[] args) => (T)StoreRegistration.ForMigration(typeof(T), "Server=none;Database=none");
}
