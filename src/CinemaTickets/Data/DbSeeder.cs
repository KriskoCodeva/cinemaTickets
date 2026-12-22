using cinemaTickets.Data.Enums;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data
{
    // Adds example data. Program.cs calls it only in Development.
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext db)
        {
            // If there is any data already, leave the database as it is.
            if (await db.Cinemas.AnyAsync() || await db.Actors.AnyAsync() || await db.Producers.AnyAsync() || await db.Movies.AnyAsync())
            {
                return;
            }

            var cinemas = new List<Cinema>();
            var actors = new List<Actor>();
            var producers = new List<Producer>();

            for (var i = 1; i <= 5; i++)
            {
                cinemas.Add(new Cinema
                {
                    Name = $"Cinema {i}",
                    Description = $"This is the description of cinema {i}",
                    Logo = "/images/cinema.svg"
                });
                actors.Add(new Actor
                {
                    FullName = $"Actor {i}",
                    Bio = $"This is the biography of actor {i}",
                    ProfilePictureURL = "/images/person.svg"
                });
                producers.Add(new Producer
                {
                    FullName = $"Producer {i}",
                    Bio = $"This is the biography of producer {i}",
                    ProfilePictureURL = "/images/person.svg"
                });
            }

            var today = DateTime.Today;

            // The movies point to the objects above, not to fixed Id numbers.
            var movies = new List<Movie>
            {
                new()
                {
                    Name = "Life",
                    Description = "This is the Life movie description",
                    Price = 39.50m,
                    ImageURL = "/images/movies/life.svg",
                    StartDate = today.AddDays(-10),
                    EndDate = today.AddDays(10),
                    MovieCategory = MovieCategory.Documentary,
                    Cinema = cinemas[2],
                    Producer = producers[2],
                    ActorsMovies = Cast(actors[0], actors[2])
                },
                new()
                {
                    Name = "The Shawshank Redemption",
                    Description = "This is the Shawshank Redemption description",
                    Price = 29.50m,
                    ImageURL = "/images/movies/shawshank.svg",
                    StartDate = today,
                    EndDate = today.AddDays(3),
                    MovieCategory = MovieCategory.Action,
                    Cinema = cinemas[0],
                    Producer = producers[0],
                    ActorsMovies = Cast(actors[0], actors[3])
                },
                new()
                {
                    Name = "Ghost",
                    Description = "This is the Ghost movie description",
                    Price = 39.50m,
                    ImageURL = "/images/movies/ghost.svg",
                    StartDate = today,
                    EndDate = today.AddDays(7),
                    MovieCategory = MovieCategory.Horror,
                    Cinema = cinemas[3],
                    Producer = producers[3],
                    ActorsMovies = Cast(actors[0], actors[1], actors[4])
                },
                new()
                {
                    Name = "Race",
                    Description = "This is the Race movie description",
                    Price = 39.50m,
                    ImageURL = "/images/movies/race.svg",
                    StartDate = today.AddDays(-10),
                    EndDate = today.AddDays(-5),
                    MovieCategory = MovieCategory.Documentary,
                    Cinema = cinemas[0],
                    Producer = producers[1],
                    ActorsMovies = Cast(actors[1], actors[2], actors[3])
                },
                new()
                {
                    Name = "Scoob",
                    Description = "This is the Scoob movie description",
                    Price = 39.50m,
                    ImageURL = "/images/movies/scoob.svg",
                    StartDate = today.AddDays(-10),
                    EndDate = today.AddDays(-2),
                    MovieCategory = MovieCategory.Cartoon,
                    Cinema = cinemas[0],
                    Producer = producers[2],
                    ActorsMovies = Cast(actors[1], actors[2], actors[3], actors[4])
                },
                new()
                {
                    Name = "Cold Soles",
                    Description = "This is the Cold Soles movie description",
                    Price = 39.50m,
                    ImageURL = "/images/movies/cold-soles.svg",
                    StartDate = today.AddDays(3),
                    EndDate = today.AddDays(20),
                    MovieCategory = MovieCategory.Drama,
                    Cinema = cinemas[0],
                    Producer = producers[4],
                    ActorsMovies = Cast(actors[2], actors[3], actors[4])
                }
            };

            db.Cinemas.AddRange(cinemas);
            db.Actors.AddRange(actors);
            db.Producers.AddRange(producers);
            db.Movies.AddRange(movies);
            await db.SaveChangesAsync();
        }

        private static List<ActorMovie> Cast(params Actor[] actors)
        {
            return actors.Select(actor => new ActorMovie { Actor = actor }).ToList();
        }
    }
}
