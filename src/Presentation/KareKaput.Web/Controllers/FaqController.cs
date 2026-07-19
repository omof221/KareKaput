using KareKaput.Application.Features.Faqs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class FaqController(IMediator mediator) : Controller
{
    [Route("/sss")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var faqs = await mediator.Send(new GetActiveFaqsQuery(), cancellationToken);
        return View(faqs);
    }
}
