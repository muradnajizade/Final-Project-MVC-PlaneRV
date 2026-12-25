using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers
{
    [Route("flights")]
    public class FlightsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
