using KareKaput.Application.Features.Pages;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class PageController(IMediator mediator) : Controller
{
    [Route("/sayfa/{slug}")]
    [Route("/kvkk", Order = 1)]
    public async Task<IActionResult> Detail(string? slug, CancellationToken cancellationToken)
    {
        slug ??= "kvkk";
        var page = await mediator.Send(new GetPageBySlugQuery(slug), cancellationToken);
        if (page is null) return NotFound();
        return View(page);
    }
}
