using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class ActorsController : Controller
    {
        private readonly IEntityService<Actor> _service;

        public ActorsController(IEntityService<Actor> service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return View(await _service.GetAllAsync(cancellationToken));
        }

        public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
        {
            var actor = await _service.GetByIdAsync(id, cancellationToken);
            return actor == null ? NotFound() : View(actor);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("FullName,ProfilePictureURL,Bio")] Actor actor, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(actor);
            }

            await _service.AddAsync(actor, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var actor = await _service.GetByIdAsync(id, cancellationToken);
            return actor == null ? NotFound() : View(actor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,ProfilePictureURL,Bio")] Actor actor, CancellationToken cancellationToken)
        {
            if (id != actor.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(actor);
            }

            await _service.UpdateAsync(actor, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var actor = await _service.GetByIdAsync(id, cancellationToken);
            return actor == null ? NotFound() : View(actor);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            return deleted ? RedirectToAction(nameof(Index)) : NotFound();
        }
    }
}
