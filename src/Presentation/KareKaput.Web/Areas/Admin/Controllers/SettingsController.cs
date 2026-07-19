using KareKaput.Application.Features.SiteSettings;
using KareKaput.Domain.Configurations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SettingsController(IMediator mediator, IWebHostEnvironment env) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await mediator.Send(new GetSiteSettingsQuery(), ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Dictionary<string, string?> settings, CancellationToken ct)
    {
        await mediator.Send(new UpdateSiteSettingsCommand(settings), ct);
        TempData["Success"] = "Ayarlar kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> UploadBrochure(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0 || Path.GetExtension(file.FileName).ToLowerInvariant() != ".pdf")
        {
            TempData["Error"] = "Lütfen bir PDF dosyası seçin.";
            return RedirectToAction(nameof(Index));
        }

        var webPath = await SaveAsync(file, "brosur.pdf", ct);
        await mediator.Send(new UpdateSiteSettingsCommand(
            new Dictionary<string, string?> { [SiteSettingKeys.MailBrochurePath] = webPath }), ct);
        TempData["Success"] = "Tanıtım broşürü yüklendi. Cevap maillerine eklenebilir.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadLogo(IFormFile file, CancellationToken ct)
    {
        var ext = Path.GetExtension(file?.FileName ?? string.Empty).ToLowerInvariant();
        if (file is null || file.Length == 0 || ext is not (".png" or ".jpg" or ".jpeg"))
        {
            TempData["Error"] = "Lütfen png veya jpg formatında bir logo seçin.";
            return RedirectToAction(nameof(Index));
        }

        var webPath = await SaveAsync(file, "logo" + ext, ct);
        await mediator.Send(new UpdateSiteSettingsCommand(
            new Dictionary<string, string?> { [SiteSettingKeys.MailLogoPath] = webPath }), ct);
        TempData["Success"] = "Mail logosu yüklendi. Cevap maillerinin altında görünecek.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveAsync(IFormFile file, string fileName, CancellationToken ct)
    {
        var dir = Path.Combine(env.WebRootPath, "uploads", "email");
        Directory.CreateDirectory(dir);
        var full = Path.Combine(dir, fileName);
        await using var stream = System.IO.File.Create(full);
        await file.CopyToAsync(stream, ct);
        return $"/uploads/email/{fileName}";
    }
}
