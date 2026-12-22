using cinemaTickets.Data.Services;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMoviesService _service;

        public MoviesController(IMoviesService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await _service.GetAllAsync(cancellationToken: cancellationToken));
        }

        public async Task<IActionResult> Filter(string? searchString, CancellationToken cancellationToken)
        {
            ViewData["Search"] = searchString;
            return View(nameof(Index), await _service.GetAllAsync(searchString, cancellationToken));
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var movie = await _service.GetByIdAsync(id, cancellationToken);
            return movie == null ? NotFound() : View(movie);
        }
    }
}
