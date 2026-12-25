using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers
{
    [Route("confirmation")]
    public class ConfirmationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
