using KareKaput.Application.Features.DemoRequests.Commands.CreateDemoRequest;
using KareKaput.Web.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class ContactController(IMediator mediator) : Controller
{
    [Route("/iletisim")]
    public IActionResult Index() => View(new DemoRequestViewModel());

    [HttpPost("/iletisim")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DemoRequestViewModel model, CancellationToken cancellationToken)
    {
        // Honeypot doluysa bot — sessizce başarılı gibi davran.
        if (!string.IsNullOrEmpty(model.Website))
            return RedirectToAction(nameof(Success));

        if (!ModelState.IsValid)
            return View(model);

        await mediator.Send(new CreateDemoRequestCommand(
            model.FullName, model.ServiceName, model.Phone, model.Email, model.Message, model.KvkkApproved), cancellationToken);

        return RedirectToAction(nameof(Success));
    }

    [Route("/iletisim/tesekkurler")]
    public IActionResult Success() => View();
}
