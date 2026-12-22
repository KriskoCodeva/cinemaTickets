using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CinemaTickets.Tests
{
    public class MoviesControllerTests
    {
        private readonly Mock<IMoviesService> _service = new();

        [Fact]
        public async Task Details_ReturnsNotFound_WhenMovieDoesNotExist()
        {
            var controller = new MoviesController(_service.Object);

            Assert.IsType<NotFoundResult>(await controller.Details(999, default));
        }

        [Fact]
        public async Task Details_ReturnsViewWithMovie()
        {
            var movie = new Movie { Id = 1, Name = "Avatar" };
            _service.Setup(s => s.GetByIdAsync(1, default)).ReturnsAsync(movie);
            var controller = new MoviesController(_service.Object);

            var view = Assert.IsType<ViewResult>(await controller.Details(1, default));

            Assert.Same(movie, view.Model);
        }
    }
}
