using cinemaTickets.Data.Enums;
using cinemaTickets.Models;

namespace CinemaTickets.Tests
{
    public static class TestData
    {
        public static Actor Actor(string name = "Test Actor") => new()
        {
            FullName = name,
            Bio = "Actor biography",
            ProfilePictureURL = "/images/person.svg"
        };

        public static Producer Producer(string name = "Test Producer") => new()
        {
            FullName = name,
            Bio = "Producer biography",
            ProfilePictureURL = "/images/person.svg"
        };

        public static Cinema Cinema(string name = "Test Cinema") => new()
        {
            Name = name,
            Description = "Cinema description",
            Logo = "/images/cinema.svg"
        };

        public static Movie Movie(string name, string description) => new()
        {
            Name = name,
            Description = description,
            Price = 10,
            ImageURL = "/images/movie.svg",
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 2, 1),
            MovieCategory = MovieCategory.Drama,
            Cinema = Cinema(),
            Producer = Producer()
        };
    }
}
