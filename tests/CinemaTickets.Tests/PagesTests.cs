using System.Net;

namespace CinemaTickets.Tests
{
    public class PagesTests : IClassFixture<CinemaFactory>
    {
        private readonly CinemaFactory _factory;
        private readonly HttpClient _client;

        public PagesTests(CinemaFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/Movies")]
        [InlineData("/Movies/Details/1")]
        [InlineData("/Movies/Filter?searchString=Shaw")]
        [InlineData("/Actors")]
        [InlineData("/Actors/Details/1")]
        [InlineData("/Producers")]
        [InlineData("/Producers/Details/1")]
        [InlineData("/Cinemas")]
        [InlineData("/Cinemas/Details/1")]
        [InlineData("/Account/Login")]
        public async Task Page_Returns200(string url)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Theory]
        [InlineData("/No/Such/Page")]
        [InlineData("/Movies/Details/999")]
        [InlineData("/Actors/Details/999")]
        [InlineData("/Producers/Details/999")]
        [InlineData("/Cinemas/Details/999")]
        public async Task MissingPageOrRecord_Returns404WithOurPage(string url)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Contains("Page not found", await response.Content.ReadAsStringAsync());
        }

        [Theory]
        [InlineData("/Movies/Create")]
        [InlineData("/Movies/Edit/1")]
        [InlineData("/Movies/Delete/1")]
        [InlineData("/Actors/Create")]
        [InlineData("/Actors/Edit/1")]
        [InlineData("/Actors/Delete/1")]
        [InlineData("/Producers/Create")]
        [InlineData("/Producers/Edit/1")]
        [InlineData("/Producers/Delete/1")]
        [InlineData("/Cinemas/Create")]
        [InlineData("/Cinemas/Edit/1")]
        [InlineData("/Cinemas/Delete/1")]
        public async Task AdminPage_NeedsLogin(string url)
        {
            var guestResponse = await _client.GetAsync(url);
            Assert.Equal(HttpStatusCode.Redirect, guestResponse.StatusCode);
            Assert.StartsWith("/Account/Login", guestResponse.Headers.Location?.PathAndQuery);

            var admin = await _factory.CreateAdminClientAsync();
            var adminResponse = await admin.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, adminResponse.StatusCode);
        }

        [Fact]
        public async Task Login_WithWrongPassword_IsRejected()
        {
            var response = await _client.PostFormAsync("/Account/Login", new()
            {
                ["Email"] = "nobody@example.com",
                ["Password"] = "wrong"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Wrong email or password", await response.Content.ReadAsStringAsync());
        }
    }
}
