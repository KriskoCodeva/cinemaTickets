using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class ProducersController : Controller
    {
        private readonly IEntityService<Producer> _service;

        public ProducersController(IEntityService<Producer> service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await _service.GetAllAsync(cancellationToken));
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var producer = await _service.GetByIdAsync(id, cancellationToken);
            return producer == null ? NotFound() : View(producer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("FullName,ProfilePictureURL,Bio")] Producer producer, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(producer);
            }

            await _service.AddAsync(producer, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var producer = await _service.GetByIdAsync(id, cancellationToken);
            return producer == null ? NotFound() : View(producer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,ProfilePictureURL,Bio")] Producer producer, CancellationToken cancellationToken)
        {
            if (id != producer.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(producer);
            }

            await _service.UpdateAsync(producer, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var producer = await _service.GetByIdAsync(id, cancellationToken);
            return producer == null ? NotFound() : View(producer);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            return deleted ? RedirectToAction(nameof(Index)) : NotFound();
        }
    }
}
