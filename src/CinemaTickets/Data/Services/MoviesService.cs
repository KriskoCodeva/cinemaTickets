using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class MoviesService : IMoviesService
    {
        private readonly ApplicationDbContext _db;

        public MoviesService(ApplicationDbContext db)
        {
            _db = db;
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
                .Include(m => m.Actors_Movies)
                .ThenInclude(am => am.Actor)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }
    }
}
