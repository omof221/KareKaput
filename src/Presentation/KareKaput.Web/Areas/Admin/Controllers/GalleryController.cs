using KareKaput.Application.Features.Gallery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class GalleryController(IMediator mediator, IWebHostEnvironment env) : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await mediator.Send(new GetAllGalleryImagesQuery(), ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> Upload(string title, string? category, int displayOrder, IFormFile file, CancellationToken ct)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.Length == 0 || !AllowedExtensions.Contains(ext))
        {
            TempData["Error"] = "Geçersiz dosya. Yalnız jpg, png ve webp yüklenebilir.";
            return RedirectToAction(nameof(Index));
        }

        var uploadDir = Path.Combine(env.WebRootPath, "uploads", "gallery");
        Directory.CreateDirectory(uploadDir);
        var fileName = $"{Guid.NewGuid():N}{ext}";
        await using (var stream = System.IO.File.Create(Path.Combine(uploadDir, fileName)))
            await file.CopyToAsync(stream, ct);

        await mediator.Send(new CreateGalleryImageCommand(
            string.IsNullOrWhiteSpace(title) ? file.FileName : title,
            $"/uploads/gallery/{fileName}", category, displayOrder), ct);

        TempData["Success"] = "Görsel yüklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteGalleryImageCommand(id), ct);
        TempData["Success"] = "Silindi.";
        return RedirectToAction(nameof(Index));
    }
}
