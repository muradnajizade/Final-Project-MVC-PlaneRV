using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers
{
    [Route("my-trips")]
    public class TripsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
