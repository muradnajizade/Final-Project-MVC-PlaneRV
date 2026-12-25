using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers
{
    [Route("login")]
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
