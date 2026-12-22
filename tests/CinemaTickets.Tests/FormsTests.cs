using System.Net;
using System.Text.RegularExpressions;
using cinemaTickets.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaTickets.Tests
{
    // Sends real forms to the running application.
    public class FormsTests : IClassFixture<CinemaFactory>
    {
        private readonly CinemaFactory _factory;
        private readonly HttpClient _client;

        public FormsTests(CinemaFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Post_WithoutAntiforgeryToken_IsRejected()
        {
            var response = await _client.PostAsync("/Actors/Delete/1", new FormUrlEncodedContent([]));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateMovie_SavesPriceAndActors()
        {
            var response = await PostFormAsync("/Movies/Create", new()
            {
                ["Name"] = "New movie",
                ["Description"] = "Added by a test",
                ["ImageURL"] = "/images/movies/life.svg",
                ["Price"] = "12.50",
                ["StartDate"] = "2026-01-01",
                ["EndDate"] = "2026-02-01",
                ["MovieCategory"] = "2",
                ["CinemaId"] = "1",
                ["ProducerId"] = "1",
                ["ActorIds"] = "2"
            });

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var movie = await db.Movies.Include(m => m.ActorsMovies).SingleAsync(m => m.Name == "New movie");
            Assert.Equal(12.50m, movie.Price);
            Assert.Equal(2, Assert.Single(movie.ActorsMovies).ActorId);
        }

        [Fact]
        public async Task CreateMovie_WithMissingCinema_ShowsTheFormAgain()
        {
            var response = await PostFormAsync("/Movies/Create", new()
            {
                ["Name"] = "Movie without cinema",
                ["Description"] = "Added by a test",
                ["ImageURL"] = "/images/movies/life.svg",
                ["Price"] = "12.50",
                ["StartDate"] = "2026-01-01",
                ["EndDate"] = "2026-02-01",
                ["MovieCategory"] = "2",
                ["CinemaId"] = "999",
                ["ProducerId"] = "1"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Choose a cinema", await response.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task EditActor_WithDifferentIds_IsRejected()
        {
            var response = await PostFormAsync("/Actors/Edit/1", new()
            {
                ["Id"] = "2",
                ["FullName"] = "Changed",
                ["Bio"] = "Changed",
                ["ProfilePictureURL"] = "/images/person.svg"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // Opens the page, takes the hidden antiforgery token from it and sends the form.
        private async Task<HttpResponseMessage> PostFormAsync(string url, Dictionary<string, string> fields)
        {
            var html = await _client.GetStringAsync(url);
            var token = Regex.Match(html, "__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
            fields["__RequestVerificationToken"] = token;

            return await _client.PostAsync(url, new FormUrlEncodedContent(fields));
        }
    }
}
