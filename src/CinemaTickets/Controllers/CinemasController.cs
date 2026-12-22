using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.Forms;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public IActionResult Create()
        {
            return View(new CinemaFormModel());
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost]
        public async Task<IActionResult> Create(CinemaFormModel form, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            var cinema = new Cinema();
            form.CopyTo(cinema);
            await _service.AddAsync(cinema, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);
            return cinema == null ? NotFound() : View(CinemaFormModel.From(cinema));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, CinemaFormModel form, CancellationToken cancellationToken)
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

            var cinema = await _service.GetByIdAsync(id, cancellationToken);
            if (cinema == null)
            {
                return NotFound();
            }

            form.CopyTo(cinema);
            await _service.UpdateAsync(cinema, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);
            return cinema == null ? NotFound() : View(cinema);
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
