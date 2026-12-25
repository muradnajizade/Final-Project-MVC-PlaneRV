using Microsoft.AspNetCore.Mvc;

namespace JetWayMVC.Controllers
{
    [Route("payment")]
    public class PaymentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
