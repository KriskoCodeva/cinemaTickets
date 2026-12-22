using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ProducersService : IProducersService
    {
        private readonly ApplicationDbContext _db;

        public ProducersService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Producer>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Producers.ToListAsync(cancellationToken);
        }

        public async Task<Producer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.Producers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(Producer producer, CancellationToken cancellationToken = default)
        {
            _db.Producers.Add(producer);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Producer producer, CancellationToken cancellationToken = default)
        {
            _db.Producers.Update(producer);
            await _db.SaveChangesAsync(cancellationToken);
        }

        // Returns false when there is no record with this id.
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var producer = await _db.Producers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (producer == null)
            {
                return false;
            }

            _db.Producers.Remove(producer);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
