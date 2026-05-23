using Microsoft.AspNetCore.Mvc;

namespace FullSecureECommercePortal.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}