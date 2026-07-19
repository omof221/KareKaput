using KareKaput.Domain.Entities;
using KareKaput.Application.Features.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ServicesController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await mediator.Send(new GetAllServicesQuery(), ct));

    public async Task<IActionResult> Edit(int? id, CancellationToken ct)
    {
        if (id is null) return View(new Service { ColorHex = "#0d6efd", IsActive = true });
        var entity = await mediator.Send(new GetServiceByIdQuery(id.Value), ct);
        if (entity is null) return NotFound();
        return View(entity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Service model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        await mediator.Send(new UpsertServiceCommand(model.Id, model.Title, model.ShortDescription,
            model.LongDescription, model.Icon, model.ImagePath, model.ColorHex, model.DisplayOrder, model.IsActive), ct);
        TempData["Success"] = "Kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteServiceCommand(id), ct);
        TempData["Success"] = "Silindi.";
        return RedirectToAction(nameof(Index));
    }
}

