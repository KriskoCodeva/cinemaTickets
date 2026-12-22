using cinemaTickets.Data.Services;
using cinemaTickets.Models;

namespace CinemaTickets.Tests
{
    public class MoviesServiceTests
    {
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
            var movies = await new MoviesService(readContext).GetAllAsync(search);

            Assert.Equal(expectedName, Assert.Single(movies).Name);
        }

        [Fact]
        public async Task GetById_LoadsCinemaProducerAndActors()
        {
            using var database = new TestDatabase();
            var movie = TestData.Movie("Life", "A space station story");
            movie.Actors_Movies.Add(new Actor_Movie { Actor = TestData.Actor("Anna") });
            using (var db = database.CreateContext())
            {
                db.Movies.Add(movie);
                await db.SaveChangesAsync();
            }

            using var readContext = database.CreateContext();
            var result = await new MoviesService(readContext).GetByIdAsync(movie.Id);

            Assert.NotNull(result);
            Assert.Equal("Test Cinema", result.Cinema?.Name);
            Assert.Equal("Test Producer", result.Producer?.FullName);
            Assert.Equal("Anna", Assert.Single(result.Actors_Movies).Actor.FullName);
        }
    }
}
