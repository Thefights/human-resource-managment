using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers.Guests
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}