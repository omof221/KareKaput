using KareKaput.Application.Features.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class FeaturesController(IMediator mediator) : Controller
{
    [Route("/ozellikler")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var services = await mediator.Send(new GetActiveServicesQuery(), cancellationToken);
        return View(services);
    }
}
