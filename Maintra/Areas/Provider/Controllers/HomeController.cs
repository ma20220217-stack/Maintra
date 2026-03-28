using Microsoft.AspNetCore.Mvc;

namespace Maintra.Areas.Provider.Controllers
{
    [Area("Provider")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
