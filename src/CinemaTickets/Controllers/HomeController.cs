using cinemaTickets.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace cinemaTickets.Controllers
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Shown when the application throws an exception.
        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return ErrorPage();
        }

        // Shown for answers without a page of their own: 404, 400 and so on.
        [IgnoreAntiforgeryToken]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult StatusPage(int code)
        {
            var original = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            _logger.LogWarning("Status {Code} for {Path}", code, original?.OriginalPath);

            return code == StatusCodes.Status404NotFound ? View("NotFound") : ErrorPage();
        }

        private ViewResult ErrorPage()
        {
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
