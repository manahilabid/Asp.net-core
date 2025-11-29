using System.Diagnostics;
using class_11.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace class_11.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("username","manahilabid");
            HttpContext.Session.SetInt32("userid",01);
            HttpContext.Session.SetString("email", "manahil@gmail.com");
            HttpContext.Session.SetString("email", "manahil@gmail.com");
            return View();
        }
        public IActionResult About()
        {
            HttpContext.Session.Remove("userId");
            HttpContext.Session.Clear();

            ViewBag.user = HttpContext.Session.GetString("username");
            ViewBag.userid = HttpContext.Session.GetInt32("userid");
            ViewBag.email = HttpContext.Session.GetString("email");
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
