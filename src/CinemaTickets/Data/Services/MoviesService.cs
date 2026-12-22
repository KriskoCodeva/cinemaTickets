using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class MoviesService : IMoviesService
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<MoviesService> _logger;

        public MoviesService(ApplicationDbContext db, ILogger<MoviesService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<Movie>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default)
        {
            IQueryable<Movie> movies = _db.Movies.Include(m => m.Cinema);

            // The filter is added to the query, so the database does the searching.
            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                movies = movies.Where(m => m.Name.Contains(text) || m.Description.Contains(text));
            }

            return await movies.OrderBy(m => m.Name).ToListAsync(cancellationToken);
        }

        public async Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.Movies
                .Include(m => m.Cinema)
                .Include(m => m.Producer)
                .Include(m => m.ActorsMovies)
                .ThenInclude(am => am.Actor)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }

        public async Task AddAsync(Movie movie, List<int> actorIds, CancellationToken cancellationToken = default)
        {
            await SetActorsAsync(movie, actorIds, cancellationToken);
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Added movie {Id}", movie.Id);
        }

        // The movie must come from GetByIdAsync, so that its current actors are loaded.
        public async Task UpdateAsync(Movie movie, List<int> actorIds, CancellationToken cancellationToken = default)
        {
            await SetActorsAsync(movie, actorIds, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Updated movie {Id}", movie.Id);
        }

        // Returns false when there is no movie with this id.
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var movie = await _db.Movies.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
            if (movie == null)
            {
                _logger.LogWarning("Movie {Id} was not found, nothing was deleted", id);
                return false;
            }

            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Deleted movie {Id}", id);
            return true;
        }

        private async Task SetActorsAsync(Movie movie, List<int> actorIds, CancellationToken cancellationToken)
        {
            // Remove the actors that are no longer selected.
            movie.ActorsMovies.RemoveAll(am => !actorIds.Contains(am.ActorId));

            // Add the new ones. Ids that do not exist in the database are ignored.
            var currentIds = movie.ActorsMovies.Select(am => am.ActorId).ToList();
            var newActors = await _db.Actors
                .Where(a => actorIds.Contains(a.Id) && !currentIds.Contains(a.Id))
                .ToListAsync(cancellationToken);

            foreach (var actor in newActors)
            {
                movie.ActorsMovies.Add(new ActorMovie { Actor = actor });
            }
        }
    }
}
