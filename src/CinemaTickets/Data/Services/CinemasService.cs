using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class CinemasService : ICinemasService
    {
        private readonly ApplicationDbContext _db;

        public CinemasService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Cinema>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Cinemas.ToListAsync(cancellationToken);
        }

        public async Task<Cinema?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.Cinemas.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(Cinema cinema, CancellationToken cancellationToken = default)
        {
            _db.Cinemas.Add(cinema);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Cinema cinema, CancellationToken cancellationToken = default)
        {
            _db.Cinemas.Update(cinema);
            await _db.SaveChangesAsync(cancellationToken);
        }

        // Returns false when there is no record with this id.
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var cinema = await _db.Cinemas.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (cinema == null)
            {
                return false;
            }

            _db.Cinemas.Remove(cinema);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
