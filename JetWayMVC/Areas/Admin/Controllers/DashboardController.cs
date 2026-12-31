using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
