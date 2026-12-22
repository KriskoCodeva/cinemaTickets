using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ActorsService : IActorsService
    {
        private readonly ApplicationDbContext _db;

        public ActorsService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<Actor>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Actors.ToListAsync(cancellationToken);
        }

        public async Task<Actor?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.Actors.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(Actor actor, CancellationToken cancellationToken = default)
        {
            _db.Actors.Add(actor);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(Actor actor, CancellationToken cancellationToken = default)
        {
            _db.Actors.Update(actor);
            await _db.SaveChangesAsync(cancellationToken);
        }

        // Returns false when there is no record with this id.
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var actor = await _db.Actors.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (actor == null)
            {
                return false;
            }

            _db.Actors.Remove(actor);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
