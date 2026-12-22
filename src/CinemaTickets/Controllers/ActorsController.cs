using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.Forms;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public IActionResult Create()
        {
            return View(new PersonFormModel());
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost]
        public async Task<IActionResult> Create(PersonFormModel form, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            var actor = new Actor();
            form.CopyTo(actor);
            await _service.AddAsync(actor, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var actor = await _service.GetByIdAsync(id, cancellationToken);
            return actor == null ? NotFound() : View(PersonFormModel.From(actor));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, PersonFormModel form, CancellationToken cancellationToken)
        {
            // The id in the address and the id in the form must be the same record.
            if (id != form.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(form);
            }

            var actor = await _service.GetByIdAsync(id, cancellationToken);
            if (actor == null)
            {
                return NotFound();
            }

            form.CopyTo(actor);
            await _service.UpdateAsync(actor, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var actor = await _service.GetByIdAsync(id, cancellationToken);
            return actor == null ? NotFound() : View(actor);
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            return deleted ? RedirectToAction(nameof(Index)) : NotFound();
        }
    }
}
