using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers
{
    [Route("seats")]
    public class SeatsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
