using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IMoviesService
    {
        // Returns all movies, or only the ones whose name or description contains the search text.
        Task<List<Movie>> GetAllAsync(string? search = null, CancellationToken cancellationToken = default);
        Task<Movie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
