using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface ICinemasService
    {
        Task<List<Cinema>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Cinema?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(Cinema cinema, CancellationToken cancellationToken = default);
        Task UpdateAsync(Cinema cinema, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
