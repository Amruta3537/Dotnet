using Microsoft.AspNetCore.Mvc;

namespace Exp6MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Welcome to EXP 6 MVC Project";
            return View();
        }

        public IActionResult Customer()
        {
            ViewBag.Name = "Amruta";
            ViewBag.City = "Sangli";
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
