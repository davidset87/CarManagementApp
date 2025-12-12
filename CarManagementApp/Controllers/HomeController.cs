using Microsoft.AspNetCore.Mvc;

namespace CarManagementApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult ApiDemo()
        {
            return View();
        }
    }
}