using KareKaput.Application.Features.ContactMessages;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class MessagesController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await mediator.Send(new GetContactMessagesQuery(), ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id, CancellationToken ct)
    {
        await mediator.Send(new MarkContactMessageReadCommand(id), ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteContactMessageCommand(id), ct);
        TempData["Success"] = "Silindi.";
        return RedirectToAction(nameof(Index));
    }
}
