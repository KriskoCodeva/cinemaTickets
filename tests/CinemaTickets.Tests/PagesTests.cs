using System.Net;

namespace CinemaTickets.Tests
{
    public class PagesTests : IClassFixture<CinemaFactory>
    {
        private readonly HttpClient _client;

        public PagesTests(CinemaFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/Movies")]
        [InlineData("/Movies/Details/1")]
        [InlineData("/Movies/Filter?searchString=Shaw")]
        [InlineData("/Movies/Create")]
        [InlineData("/Movies/Edit/1")]
        [InlineData("/Movies/Delete/1")]
        [InlineData("/Actors")]
        [InlineData("/Actors/Details/1")]
        [InlineData("/Actors/Create")]
        [InlineData("/Actors/Edit/1")]
        [InlineData("/Actors/Delete/1")]
        [InlineData("/Producers")]
        [InlineData("/Producers/Details/1")]
        [InlineData("/Producers/Create")]
        [InlineData("/Producers/Edit/1")]
        [InlineData("/Producers/Delete/1")]
        [InlineData("/Cinemas")]
        [InlineData("/Cinemas/Details/1")]
        [InlineData("/Cinemas/Create")]
        [InlineData("/Cinemas/Edit/1")]
        [InlineData("/Cinemas/Delete/1")]
        public async Task Page_Returns200(string url)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Theory]
        [InlineData("/Movies/Details/999")]
        [InlineData("/Actors/Details/999")]
        [InlineData("/Producers/Details/999")]
        [InlineData("/Cinemas/Details/999")]
        public async Task MissingRecord_Returns404(string url)
        {
            var response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
