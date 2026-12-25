using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers
{
    [Route("passengers")]
    public class PassengersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
