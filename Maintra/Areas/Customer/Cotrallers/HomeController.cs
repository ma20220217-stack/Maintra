using Microsoft.AspNetCore.Mvc;

namespace Maintra.Areas.Customer.Cotrallers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
