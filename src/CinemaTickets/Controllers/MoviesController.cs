using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace cinemaTickets.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMoviesService _service;
        private readonly IEntityService<Cinema> _cinemas;
        private readonly IEntityService<Producer> _producers;
        private readonly IEntityService<Actor> _actors;

        public MoviesController(
            IMoviesService service,
            IEntityService<Cinema> cinemas,
            IEntityService<Producer> producers,
            IEntityService<Actor> actors)
        {
            _service = service;
            _cinemas = cinemas;
            _producers = producers;
            _actors = actors;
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

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public async Task<IActionResult> Create(CancellationToken cancellationToken)
        {
            await LoadListsAsync(cancellationToken);
            return View(new MovieFormModel());
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost]
        public async Task<IActionResult> Create(MovieFormModel form, CancellationToken cancellationToken)
        {
            await CheckCinemaAndProducerAsync(form, cancellationToken);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(cancellationToken);
                return View(form);
            }

            var movie = new Movie();
            form.CopyTo(movie);
            await _service.AddAsync(movie, form.ActorIds, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var movie = await _service.GetByIdAsync(id, cancellationToken);
            if (movie == null)
            {
                return NotFound();
            }

            await LoadListsAsync(cancellationToken);
            return View(MovieFormModel.From(movie));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, MovieFormModel form, CancellationToken cancellationToken)
        {
            // The id in the address and the id in the form must be the same record.
            if (id != form.Id)
            {
                return BadRequest();
            }

            await CheckCinemaAndProducerAsync(form, cancellationToken);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(cancellationToken);
                return View(form);
            }

            var movie = await _service.GetByIdAsync(id, cancellationToken);
            if (movie == null)
            {
                return NotFound();
            }

            form.CopyTo(movie);
            await _service.UpdateAsync(movie, form.ActorIds, cancellationToken);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var movie = await _service.GetByIdAsync(id, cancellationToken);
            return movie == null ? NotFound() : View(movie);
        }

        [Authorize(Roles = AdminSeeder.AdminRole)]
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var deleted = await _service.DeleteAsync(id, cancellationToken);
            return deleted ? RedirectToAction(nameof(Index)) : NotFound();
        }

        // The choices for the drop-down lists in the form.
        private async Task LoadListsAsync(CancellationToken cancellationToken)
        {
            ViewBag.Cinemas = new SelectList(await _cinemas.GetAllAsync(cancellationToken), "Id", "Name");
            ViewBag.Producers = new SelectList(await _producers.GetAllAsync(cancellationToken), "Id", "FullName");
            ViewBag.Actors = new SelectList(await _actors.GetAllAsync(cancellationToken), "Id", "FullName");
        }

        // Someone may have deleted the cinema or the producer while the form was open.
        private async Task CheckCinemaAndProducerAsync(MovieFormModel form, CancellationToken cancellationToken)
        {
            if (await _cinemas.GetByIdAsync(form.CinemaId, cancellationToken) == null)
            {
                ModelState.AddModelError(nameof(form.CinemaId), "Choose a cinema");
            }

            if (await _producers.GetByIdAsync(form.ProducerId, cancellationToken) == null)
            {
                ModelState.AddModelError(nameof(form.ProducerId), "Choose a producer");
            }
        }
    }
}
