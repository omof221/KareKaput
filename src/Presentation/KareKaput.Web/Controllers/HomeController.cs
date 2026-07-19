using KareKaput.Application.Features.Services;
using KareKaput.Application.Features.Testimonials;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class HomeController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.Services = await mediator.Send(new GetActiveServicesQuery(), cancellationToken);
        ViewBag.Testimonials = await mediator.Send(new GetActiveTestimonialsQuery(), cancellationToken);
        return View();
    }

    [Route("/Home/Error")]
    public IActionResult Error() => View();
}
