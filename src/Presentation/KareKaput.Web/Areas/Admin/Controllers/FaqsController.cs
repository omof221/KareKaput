using KareKaput.Domain.Entities;
using KareKaput.Application.Features.Faqs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class FaqsController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await mediator.Send(new GetAllFaqsQuery(), ct));

    public async Task<IActionResult> Edit(int? id, CancellationToken ct)
    {
        if (id is null) return View(new Faq { IsActive = true });
        var entity = await mediator.Send(new GetFaqByIdQuery(id.Value), ct);
        if (entity is null) return NotFound();
        return View(entity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Faq model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        await mediator.Send(new UpsertFaqCommand(model.Id, model.Question, model.Answer, model.DisplayOrder, model.IsActive), ct);
        TempData["Success"] = "Kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteFaqCommand(id), ct);
        TempData["Success"] = "Silindi.";
        return RedirectToAction(nameof(Index));
    }
}

