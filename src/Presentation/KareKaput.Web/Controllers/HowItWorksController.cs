using Microsoft.AspNetCore.Mvc;

namespace KareKaput.Web.Controllers;

public class HowItWorksController : Controller
{
    [Route("/nasil-calisir")]
    public IActionResult Index() => View();
}
