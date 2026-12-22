using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace CinemaTickets.Tests
{
    public class ProducersServiceTests
    {
        private static EntityService<Producer> CreateService(ApplicationDbContext db)
        {
            return new EntityService<Producer>(db, NullLogger<EntityService<Producer>>.Instance);
        }

        [Fact]
        public async Task Delete_RemovesProducer_ButKeepsActorWithSameId()
        {
            using var database = new TestDatabase();
            using (var db = database.CreateContext())
            {
                var actor = TestData.Actor();
                var producer = TestData.Producer();
                actor.Id = 42;
                producer.Id = 42;
                db.Actors.Add(actor);
                db.Producers.Add(producer);
                await db.SaveChangesAsync();
            }

            using (var db = database.CreateContext())
            {
                Assert.True(await CreateService(db).DeleteAsync(42));
            }

            using (var db = database.CreateContext())
            {
                Assert.False(await db.Producers.AnyAsync(p => p.Id == 42));
                Assert.True(await db.Actors.AnyAsync(a => a.Id == 42));
            }
        }

        [Fact]
        public async Task Delete_ReturnsFalse_WhenProducerDoesNotExist()
        {
            using var database = new TestDatabase();
            using var db = database.CreateContext();

            Assert.False(await CreateService(db).DeleteAsync(999));
        }

        [Fact]
        public async Task Update_IsSavedInTheDatabase()
        {
            using var database = new TestDatabase();
            var producer = TestData.Producer("Old name");
            using (var db = database.CreateContext())
            {
                await CreateService(db).AddAsync(producer);
            }

            producer.FullName = "New name";
            using (var db = database.CreateContext())
            {
                await CreateService(db).UpdateAsync(producer);
            }

            using (var db = database.CreateContext())
            {
                Assert.Equal("New name", (await db.Producers.SingleAsync()).FullName);
            }
        }
    }
}
