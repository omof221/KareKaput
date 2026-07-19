using KareKaput.Application.Features.SiteSettings;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.ViewComponents;

public class CtaBannerViewComponent(IMediator mediator) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var settings = await mediator.Send(new GetSiteSettingsQuery());
        return View(settings);
    }
}
