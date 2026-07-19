using KareKaput.Application.Features.DemoRequests.Commands.ReplyDemoRequest;
using KareKaput.Application.Features.DemoRequests.Commands.UpdateDemoRequestStatus;
using KareKaput.Application.Features.DemoRequests.Queries.GetDemoRequestDetail;
using KareKaput.Application.Features.DemoRequests.Queries.GetDemoRequestList;
using KareKaput.Application.Features.SiteSettings;
using KareKaput.Domain.Configurations;
using KareKaput.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DemoRequestsController(IMediator mediator, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index(DemoRequestStatus? status, CancellationToken cancellationToken)
    {
        ViewBag.Status = status;
        var list = await mediator.Send(new GetDemoRequestListQuery(status), cancellationToken);
        return View(list);
    }

    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken)
    {
        var detail = await mediator.Send(new GetDemoRequestDetailQuery(id), cancellationToken);
        if (detail is null) return NotFound();
        return View(detail);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int id, string subject, string body, bool includeBrochure, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(body))
        {
            TempData["Error"] = "Konu ve mesaj içeriği zorunludur.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var settings = await mediator.Send(new GetSiteSettingsQuery(), cancellationToken);
        settings.TryGetValue(SiteSettingKeys.MailBrochurePath, out var brochureWeb);
        settings.TryGetValue(SiteSettingKeys.MailLogoPath, out var logoWeb);

        var brochureAbs = ToAbsolute(brochureWeb);
        var logoAbs = ToAbsolute(logoWeb);

        if (includeBrochure && brochureAbs is null)
            TempData["Error"] = "Tanıtım broşürü henüz yüklenmediği için eklenmeden gönderildi. (Site Ayarları'ndan yükleyebilirsiniz.)";

        var sentBy = User.Identity?.Name ?? "admin";
        var ok = await mediator.Send(
            new ReplyDemoRequestCommand(id, subject, body, sentBy, includeBrochure, brochureAbs, logoAbs), cancellationToken);

        if (ok && TempData["Error"] is null)
            TempData["Success"] = "Cevap e-posta ile gönderildi ve geçmişe kaydedildi.";
        else if (!ok)
            TempData["Error"] = "Talep bulunamadı.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    /// <summary>/uploads/... web yolunu wwwroot altındaki fiziksel yola çevirir (yoksa null).</summary>
    private string? ToAbsolute(string? webPath)
    {
        if (string.IsNullOrWhiteSpace(webPath)) return null;
        var rel = webPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var full = Path.Combine(env.WebRootPath, rel);
        return System.IO.File.Exists(full) ? full : null;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, DemoRequestStatus status, CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateDemoRequestStatusCommand(id, status), cancellationToken);
        TempData["Success"] = "Durum güncellendi.";
        return RedirectToAction(nameof(Detail), new { id });
    }
}
