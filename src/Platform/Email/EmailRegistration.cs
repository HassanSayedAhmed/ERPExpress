using Erp.Platform.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Erp.Platform.Email;

public static class EmailRegistration
{
    internal static IServiceCollection AddEmail(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EmailSettings>().Bind(configuration.GetSection(EmailSettings.Section));
        return services
            .AddPlatformContext<EmailContext>()
            .AddSingleton<IEmailTransport>(p => p.GetRequiredService<IOptions<EmailSettings>>() is { Value.Folder.Length: > 0 } settings
                ? new FolderTransport(settings)
                : new SmtpTransport(p.GetRequiredService<IOptions<EmailSettings>>()))
            .AddSingleton<EmailDispatcher>()
            .AddScoped<IEmailSender, EmailSender>();
    }
}
