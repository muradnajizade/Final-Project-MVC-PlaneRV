using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
