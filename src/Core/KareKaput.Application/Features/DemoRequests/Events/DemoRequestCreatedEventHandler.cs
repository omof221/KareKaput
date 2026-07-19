using KareKaput.Application.Interfaces;
using KareKaput.Application.Providers;
using KareKaput.Domain.Configurations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KareKaput.Application.Features.DemoRequests.Events;

/// <summary>Yeni demo talebi geldiğinde yöneticiye, yönetim sayfası linkli bildirim maili gönderir.</summary>
public sealed class DemoRequestCreatedEventHandler(
    IApplicationDbContext context,
    IEmailService emailService,
    ISiteUrlProvider urlProvider,
    ILogger<DemoRequestCreatedEventHandler> logger) : INotificationHandler<DemoRequestCreatedEvent>
{
    public async Task Handle(DemoRequestCreatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var adminEmail = await context.SiteSettings.AsNoTracking()
                .Where(s => s.Key == SiteSettingKeys.AdminNotifyEmail)
                .Select(s => s.Value)
                .FirstOrDefaultAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                logger.LogWarning("Yönetici bildirim e-postası tanımlı değil; demo talebi bildirimi gönderilemedi.");
                return;
            }

            var detailUrl = urlProvider.Combine($"/Admin/DemoRequests/Detail/{notification.DemoRequestId}");
            var body = $"""
                <div style="font-family:Segoe UI,Arial,sans-serif;max-width:560px;margin:auto;background:#0F172A;color:#fff;border-radius:12px;padding:32px">
                  <h2 style="margin:0 0 16px">Yeni Demo Talebi</h2>
                  <p style="color:#cbd5e1">KareKaput sitesinden yeni bir demo talebi geldi:</p>
                  <table style="width:100%;color:#e2e8f0;font-size:14px;border-collapse:collapse">
                    <tr><td style="padding:6px 0;color:#94a3b8">Ad Soyad</td><td>{notification.FullName}</td></tr>
                    <tr><td style="padding:6px 0;color:#94a3b8">Servis</td><td>{notification.ServiceName}</td></tr>
                    <tr><td style="padding:6px 0;color:#94a3b8">E-posta</td><td>{notification.Email}</td></tr>
                    <tr><td style="padding:6px 0;color:#94a3b8">Telefon</td><td>{notification.Phone}</td></tr>
                  </table>
                  <a href="{detailUrl}" style="display:inline-block;margin-top:24px;background:#0d6efd;color:#fff;text-decoration:none;padding:12px 24px;border-radius:8px;font-weight:600">Talebi Yönet ve Cevapla</a>
                </div>
                """;

            await emailService.SendAsync(adminEmail, $"Yeni Demo Talebi — {notification.ServiceName}", body, cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            // Bildirim maili başarısız olsa bile talep kaydı korunmalı.
            logger.LogError(ex, "Demo talebi bildirim maili gönderilemedi. TalepId: {Id}", notification.DemoRequestId);
        }
    }
}
