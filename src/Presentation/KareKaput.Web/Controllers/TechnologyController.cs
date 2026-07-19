using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class TechnologyController : Controller
{
    [Route("/teknoloji")]
    public IActionResult Index() => View();
}
