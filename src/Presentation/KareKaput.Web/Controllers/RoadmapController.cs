using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class RoadmapController : Controller
{
    [Route("/yol-haritasi")]
    public IActionResult Index() => View();
}
