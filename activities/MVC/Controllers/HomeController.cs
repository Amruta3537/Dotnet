using Microsoft.AspNetCore.Mvc;

namespace MyMVCApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Welcome to ASP.NET Core MVC";
            return View();
        }

        public IActionResult About()
        {
            ViewBag.Message = "This is About Page";
            return View();
        }
    }
}
