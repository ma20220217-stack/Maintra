using Microsoft.AspNetCore.Mvc;

namespace Maintra.Areas.Technician.Controllers
{
    [Area("Technician")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
