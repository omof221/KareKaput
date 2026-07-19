using KareKaput.Application.Interfaces;
using KareKaput.Application.Providers;
using KareKaput.Infrastructure.Providers;
using KareKaput.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KareKaput.Infrastructure.Extensions;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, MemoryCacheService>();
        services.AddSingleton<ISiteUrlProvider, SiteUrlProvider>();

        var smtpHost = configuration["Smtp:Host"];
        if (string.IsNullOrWhiteSpace(smtpHost))
        {
            // SMTP yapılandırılmamışsa mailler log'a yazılır.
            services.AddSingleton<IEmailService, DevEmailProvider>();
        }
        else
        {
            services.Configure<SmtpSettings>(configuration.GetSection("Smtp"));
            services.AddSingleton<IEmailService, SmtpEmailProvider>();
        }

        return services;
    }
}
