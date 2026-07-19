using System.Text;
using KareKaput.Application.Features.Pages;
using KareKaput.Application.Providers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class SitemapController(IMediator mediator, ISiteUrlProvider urlProvider) : Controller
{
    private static readonly string[] StaticRoutes =
        ["/", "/ozellikler", "/nasil-calisir", "/kimin-icin", "/teknoloji", "/yol-haritasi", "/sss", "/iletisim", "/kvkk"];

    [Route("/sitemap.xml")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var sb = new StringBuilder();
        sb.AppendLine("""<?xml version="1.0" encoding="UTF-8"?>""");
        sb.AppendLine("""<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">""");

        foreach (var route in StaticRoutes)
            sb.AppendLine($"  <url><loc>{urlProvider.Combine(route)}</loc></url>");

        var pages = await mediator.Send(new GetAllPagesQuery(), cancellationToken);
        foreach (var page in pages.Where(p => p.IsActive && p.Slug != "kvkk"))
            sb.AppendLine($"  <url><loc>{urlProvider.Combine($"/sayfa/{page.Slug}")}</loc></url>");

        sb.AppendLine("</urlset>");
        return Content(sb.ToString(), "application/xml", Encoding.UTF8);
    }
}
