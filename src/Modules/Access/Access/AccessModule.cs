using System.Threading.RateLimiting;
using Erp.Access.Api;
using Erp.Access.Contracts;
using Erp.Access.Data.Platform;
using Erp.Access.SignIn;
using Erp.Platform.Context;
using Erp.Platform.Data;
using Erp.Platform.Modules;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Erp.Access;

public sealed class AccessModule : IModule
{
    public string Name => "Access";

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddPlatformContext<PeopleContext>();
        services.AddOptions<SignInSettings>().Bind(configuration.GetSection(SignInSettings.Section));
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddSingleton<TryLimiter>();
        services.AddScoped<SignInService>().AddScoped<InvitationService>().AddScoped<ForgotPassword>();
        services.AddScoped<SessionStore>();
        services.AddScoped<ISessionReader>(p => p.GetRequiredService<SessionStore>());
        services.AddScoped<ISessions>(p => p.GetRequiredService<SessionStore>());
        services.AddScoped<CompanyDoor>();
        services.AddScoped<ICompanyDoor>(p => p.GetRequiredService<CompanyDoor>());
        services.AddScoped<IPersonNames>(p => p.GetRequiredService<CompanyDoor>());
        services.Configure<RateLimiterOptions>(limits => limits.AddPolicy(SessionEndpoints.SignInLimit, PerAddress));
    }

    public void MapEndpoints(IEndpointRouteBuilder routes) => SessionEndpoints.Map(routes);

    private static RateLimitPartition<string> PerAddress(HttpContext http) => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "",
        _ => new FixedWindowRateLimiterOptions
        {
            Window = TimeSpan.FromMinutes(1),
            PermitLimit = http.RequestServices.GetRequiredService<IOptions<SignInSettings>>().Value.CallsPerMinute,
        });
}
