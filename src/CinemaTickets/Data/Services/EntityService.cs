using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class EntityService<T> : IEntityService<T> where T : class, IEntity
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<EntityService<T>> _logger;

        public EntityService(ApplicationDbContext db, ILogger<EntityService<T>> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Set<T>().ToListAsync(cancellationToken);
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            _db.Set<T>().Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Added {Type} {Id}", typeof(T).Name, entity.Id);
        }

        public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            _db.Set<T>().Update(entity);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Updated {Type} {Id}", typeof(T).Name, entity.Id);
        }

        // Returns false when there is no record with this id.
        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity == null)
            {
                _logger.LogWarning("{Type} {Id} was not found, nothing was deleted", typeof(T).Name, id);
                return false;
            }

            _db.Set<T>().Remove(entity);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Deleted {Type} {Id}", typeof(T).Name, id);
            return true;
        }
    }
}
