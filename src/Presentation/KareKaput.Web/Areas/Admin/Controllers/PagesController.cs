using KareKaput.Domain.Entities;
using KareKaput.Application.Features.Pages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PagesController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await mediator.Send(new GetAllPagesQuery(), ct));

    public async Task<IActionResult> Edit(int? id, CancellationToken ct)
    {
        if (id is null) return View(new Page { IsActive = true });
        var entity = await mediator.Send(new GetPageByIdQuery(id.Value), ct);
        if (entity is null) return NotFound();
        return View(entity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Page model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        await mediator.Send(new UpsertPageCommand(model.Id, model.Title, model.Slug, model.Content, model.MetaDescription, model.IsActive), ct);
        TempData["Success"] = "Kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeletePageCommand(id), ct);
        TempData["Success"] = "Silindi.";
        return RedirectToAction(nameof(Index));
    }
}

