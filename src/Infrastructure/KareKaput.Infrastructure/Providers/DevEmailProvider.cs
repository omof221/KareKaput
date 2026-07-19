using KareKaput.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace KareKaput.Infrastructure.Providers;

/// <summary>SMTP yapılandırılmadan geliştirme yaparken mailleri log'a yazar.</summary>
public sealed class DevEmailProvider(ILogger<DevEmailProvider> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string htmlBody, EmailOptions? options = null, CancellationToken cancellationToken = default)
    {
        var extra = options?.AttachmentPaths is { Count: > 0 } a ? $" | Ekler: {string.Join(", ", a)}" : "";
        var logo = string.IsNullOrWhiteSpace(options?.InlineLogoPath) ? "" : $" | Logo: {options.InlineLogoPath}";
        logger.LogInformation("[DEV MAIL] Alıcı: {To} | Konu: {Subject}{Extra}{Logo}\n{Body}", to, subject, extra, logo, htmlBody);
        return Task.CompletedTask;
    }
}
