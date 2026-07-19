using KareKaput.Application.Interfaces;
using KareKaput.Domain.Entities;
using KareKaput.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KareKaput.Application.Features.DemoRequests.Commands.ReplyDemoRequest;

/// <summary>Talep sahibine siteden mail gönderir, cevabı geçmişe kaydeder ve durumu günceller.</summary>
public sealed class ReplyDemoRequestCommandHandler(IApplicationDbContext context, IEmailService emailService)
    : IRequestHandler<ReplyDemoRequestCommand, bool>
{
    public async Task<bool> Handle(ReplyDemoRequestCommand request, CancellationToken cancellationToken)
    {
        var demoRequest = await context.DemoRequests
            .FirstOrDefaultAsync(d => d.Id == request.DemoRequestId && !d.IsDeleted, cancellationToken);

        if (demoRequest is null)
            return false;

        // Admin panelden logo yüklenmişse mailin en altına inline (cid) olarak eklenir.
        var footerLogo = string.IsNullOrWhiteSpace(request.LogoAbsolutePath)
            ? ""
            : """<div style="text-align:center;padding:28px 0 4px;border-top:1px solid #e2e8f0;margin-top:24px"><img src="cid:kklogo" alt="KareKaput" style="max-width:170px;height:auto" /></div>""";

        var htmlBody = $"""
            <div style="font-family:Segoe UI,Arial,sans-serif;max-width:560px;margin:auto">
              <div style="background:#0F172A;color:#fff;border-radius:12px 12px 0 0;padding:24px 32px">
                <h2 style="margin:0">KareKaput</h2>
                <p style="margin:4px 0 0;color:#94a3b8;font-size:13px">Servisinizin dijital kimliği</p>
              </div>
              <div style="border:1px solid #e2e8f0;border-top:0;border-radius:0 0 12px 12px;padding:32px;color:#0F172A;line-height:1.6">
                {request.Body}
                {footerLogo}
              </div>
            </div>
            """;

        // Onay kutusu seçiliyse ve broşür yüklüyse eke eklenir.
        var attachments = request.IncludeBrochure && !string.IsNullOrWhiteSpace(request.BrochureAbsolutePath)
            ? new List<string> { request.BrochureAbsolutePath }
            : null;

        await emailService.SendAsync(demoRequest.Email, request.Subject, htmlBody, new EmailOptions
        {
            InlineLogoPath = request.LogoAbsolutePath,
            AttachmentPaths = attachments
        }, cancellationToken);

        context.DemoRequestReplies.Add(new DemoRequestReply
        {
            DemoRequestId = demoRequest.Id,
            Subject = request.Subject,
            Body = request.Body,
            SentByUserName = request.SentByUserName,
            SentAt = DateTime.UtcNow
        });

        demoRequest.Status = DemoRequestStatus.Yanitlandi;
        demoRequest.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
