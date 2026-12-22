using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IActorsService
    {
        Task<List<Actor>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Actor?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Actor actor, CancellationToken cancellationToken = default);
        Task UpdateAsync(Actor actor, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
