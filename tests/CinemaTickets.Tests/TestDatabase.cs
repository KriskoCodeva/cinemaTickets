using cinemaTickets.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CinemaTickets.Tests
{
    // A temporary SQLite database in memory. It disappears when the test ends.
    public sealed class TestDatabase : IDisposable
    {
        private readonly SqliteConnection _connection = new("Data Source=:memory:");

        public TestDatabase()
        {
            _connection.Open();
            using var db = CreateContext();
            db.Database.EnsureCreated();
        }

        // Every call gives a new context, so tests read what is really saved.
        public ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            return new ApplicationDbContext(options);
        }

        public void Dispose() => _connection.Dispose();
    }
}
