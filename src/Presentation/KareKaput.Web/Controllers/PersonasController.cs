using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class PersonasController : Controller
{
    [Route("/kimin-icin")]
    public IActionResult Index() => View();
}
