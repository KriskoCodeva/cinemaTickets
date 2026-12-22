
using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CinemaTickets.Tests
{
    public class ProducersServiceTests
    {
        [Fact]
        public async Task Delete_ShouldDeleteProducer_WithoutDeletingActorWithSameId()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var actor = new Actor
            {
                Id = 1,
                FullName = "Test Actor",
                Bio = "Test Biography",
                ProfilePictureURL = "actor.jpg"
            };

            var producer = new Producer
            {
                Id = 1,
                FullName = "Test Producer",
                Bio = "Test Biography",
                ProfilePictureURL = "producer.jpg"
            };

            context.Actors.Add(actor);
            context.Producers.Add(producer);
            await context.SaveChangesAsync();

            var service = new ProducersService(context);

            // Act
            await service.Delete(1);

            // Assert
            Assert.Null(await context.Producers.FindAsync(1));
            Assert.NotNull(await context.Actors.FindAsync(1));
        }
    }
}
