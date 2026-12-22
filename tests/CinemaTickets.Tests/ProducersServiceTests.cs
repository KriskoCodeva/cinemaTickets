using cinemaTickets.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace CinemaTickets.Tests
{
    public class ProducersServiceTests
    {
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
                Assert.True(await new ProducersService(db).DeleteAsync(42));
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

            Assert.False(await new ProducersService(db).DeleteAsync(999));
        }

        [Fact]
        public async Task Update_IsSavedInTheDatabase()
        {
            using var database = new TestDatabase();
            var producer = TestData.Producer("Old name");
            using (var db = database.CreateContext())
            {
                await new ProducersService(db).AddAsync(producer);
            }

            producer.FullName = "New name";
            using (var db = database.CreateContext())
            {
                await new ProducersService(db).UpdateAsync(producer);
            }

            using (var db = database.CreateContext())
            {
                Assert.Equal("New name", (await db.Producers.SingleAsync()).FullName);
            }
        }
    }
}
