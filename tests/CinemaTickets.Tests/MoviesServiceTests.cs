using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.Extensions.Logging.Abstractions;

namespace CinemaTickets.Tests
{
    public class MoviesServiceTests
    {
        private static MoviesService CreateService(ApplicationDbContext db)
        {
            return new MoviesService(db, NullLogger<MoviesService>.Instance);
        }

        [Theory]
        [InlineData("Shaw", "The Shawshank Redemption")]
        [InlineData("space", "Life")]
        public async Task GetAll_FindsMovieByPartOfNameOrDescription(string search, string expectedName)
        {
            using var database = new TestDatabase();
            using (var db = database.CreateContext())
            {
                db.Movies.Add(TestData.Movie("Life", "A space station story"));
                db.Movies.Add(TestData.Movie("The Shawshank Redemption", "A prison story"));
                await db.SaveChangesAsync();
            }

            using var readContext = database.CreateContext();
            var movies = await CreateService(readContext).GetAllAsync(search);

            Assert.Equal(expectedName, Assert.Single(movies).Name);
        }

        [Fact]
        public async Task GetById_LoadsCinemaProducerAndActors()
        {
            using var database = new TestDatabase();
            var movie = TestData.Movie("Life", "A space station story");
            movie.ActorsMovies.Add(new ActorMovie { Actor = TestData.Actor("Anna") });
            using (var db = database.CreateContext())
            {
                db.Movies.Add(movie);
                await db.SaveChangesAsync();
            }

            using var readContext = database.CreateContext();
            var result = await CreateService(readContext).GetByIdAsync(movie.Id);

            Assert.NotNull(result);
            Assert.Equal("Test Cinema", result.Cinema?.Name);
            Assert.Equal("Test Producer", result.Producer?.FullName);
            Assert.Equal("Anna", Assert.Single(result.ActorsMovies).Actor.FullName);
        }

        [Fact]
        public async Task Update_ReplacesTheActorsOfTheMovie()
        {
            using var database = new TestDatabase();
            var movie = TestData.Movie("Life", "A space station story");
            var anna = TestData.Actor("Anna");
            var boris = TestData.Actor("Boris");
            var clara = TestData.Actor("Clara");
            using (var db = database.CreateContext())
            {
                db.Actors.AddRange(anna, boris, clara);
                await db.SaveChangesAsync();
                await CreateService(db).AddAsync(movie, new List<int> { anna.Id, boris.Id });
            }

            // Boris stays, Anna is removed, Clara is new, 999 does not exist.
            using (var db = database.CreateContext())
            {
                var service = CreateService(db);
                var saved = await service.GetByIdAsync(movie.Id);
                await service.UpdateAsync(saved!, new List<int> { boris.Id, clara.Id, 999 });
            }

            using (var db = database.CreateContext())
            {
                var saved = await CreateService(db).GetByIdAsync(movie.Id);
                Assert.Equal(new[] { "Boris", "Clara" }, saved!.ActorsMovies.Select(am => am.Actor.FullName).Order());
            }
        }
    }
}
