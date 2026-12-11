using Microsoft.AspNetCore.Mvc;

namespace HydrangeaGarden.Controllers;

public class CareController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
