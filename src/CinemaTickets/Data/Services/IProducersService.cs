using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IProducersService
    {
        Task<List<Producer>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Producer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Producer producer, CancellationToken cancellationToken = default);
        Task UpdateAsync(Producer producer, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
