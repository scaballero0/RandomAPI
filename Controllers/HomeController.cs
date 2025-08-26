using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RandomAPI.Models;
using RandomAPI.Service.Interfaces;

namespace RandomAPI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITimeService _timeService;

        public HomeController(ITimeService timeService, ILogger<HomeController> logger)
        {
            _timeService = timeService;
            _logger = logger;
        }

        public IActionResult Index()
        {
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
