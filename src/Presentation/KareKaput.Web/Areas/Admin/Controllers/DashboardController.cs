using KareKaput.Application.Features.ContactMessages;
using KareKaput.Application.Features.DemoRequests.Queries.GetDemoRequestList;
using KareKaput.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController(IMediator mediator) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var requests = await mediator.Send(new GetDemoRequestListQuery(), cancellationToken);
        var messages = await mediator.Send(new GetContactMessagesQuery(), cancellationToken);

        ViewBag.NewRequests = requests.Count(r => r.Status == DemoRequestStatus.Yeni);
        ViewBag.TotalRequests = requests.Count;
        ViewBag.UnreadMessages = messages.Count(m => !m.IsRead);
        ViewBag.RecentRequests = requests.Take(6).ToList();

        // Son 6 ayın talep sayıları (Chart.js)
        var now = DateTime.UtcNow;
        var months = Enumerable.Range(0, 6).Select(i => now.AddMonths(-5 + i)).ToList();
        ViewBag.ChartLabels = months.Select(m => m.ToString("MMM yyyy", new System.Globalization.CultureInfo("tr-TR"))).ToList();
        ViewBag.ChartData = months.Select(m => requests.Count(r => r.CreatedAt.Year == m.Year && r.CreatedAt.Month == m.Month)).ToList();

        return View();
    }
}
