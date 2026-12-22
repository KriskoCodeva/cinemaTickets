using cinemaTickets.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaTickets.Tests
{
    public class MigrationsTests
    {
        // Fails when a model was changed but "dotnet ef migrations add" was forgotten.
        // It only compares the code, so no SQL Server is needed.
        [Fact]
        public void Migrations_MatchTheModel()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer("Server=not-used;Database=not-used")
                .Options;
            using var db = new ApplicationDbContext(options);

            Assert.False(db.Database.HasPendingModelChanges());
        }
    }
}
