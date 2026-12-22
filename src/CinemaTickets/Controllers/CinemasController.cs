using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class CinemasController : Controller
    {
        private readonly IEntityService<Cinema> _service;

        public CinemasController(IEntityService<Cinema> service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await _service.GetAllAsync(cancellationToken));
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);
            return cinema == null ? NotFound() : View(cinema);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("Logo,Name,Description")] Cinema cinema, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(cinema);
            }

            await _service.AddAsync(cinema, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);
            return cinema == null ? NotFound() : View(cinema);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Logo,Name,Description")] Cinema cinema, CancellationToken cancellationToken)
        {
            if (id != cinema.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(cinema);
            }

            await _service.UpdateAsync(cinema, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);
            return cinema == null ? NotFound() : View(cinema);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            return deleted ? RedirectToAction(nameof(Index)) : NotFound();
        }
    }
}
