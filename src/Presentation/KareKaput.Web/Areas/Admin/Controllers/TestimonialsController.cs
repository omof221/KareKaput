using KareKaput.Domain.Entities;
using KareKaput.Application.Features.Testimonials;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class TestimonialsController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await mediator.Send(new GetAllTestimonialsQuery(), ct));

    public async Task<IActionResult> Edit(int? id, CancellationToken ct)
    {
        if (id is null) return View(new Testimonial { IsActive = true, Rating = 5 });
        var entity = await mediator.Send(new GetTestimonialByIdQuery(id.Value), ct);
        if (entity is null) return NotFound();
        return View(entity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Testimonial model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        await mediator.Send(new UpsertTestimonialCommand(model.Id, model.Name, model.CompanyName, model.Content, model.Rating, model.DisplayOrder, model.IsActive), ct);
        TempData["Success"] = "Kaydedildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteTestimonialCommand(id), ct);
        TempData["Success"] = "Silindi.";
        return RedirectToAction(nameof(Index));
    }
}

