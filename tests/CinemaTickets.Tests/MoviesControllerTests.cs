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

        private MoviesController CreateController()
        {
            return new MoviesController(
                _service.Object,
                Mock.Of<IEntityService<Cinema>>(),
                Mock.Of<IEntityService<Producer>>(),
                Mock.Of<IEntityService<Actor>>());
        }

        [Fact]
        public async Task Details_ReturnsNotFound_WhenMovieDoesNotExist()
        {
            var controller = CreateController();

            Assert.IsType<NotFoundResult>(await controller.Details(999, default));
        }

        [Fact]
        public async Task Details_ReturnsViewWithMovie()
        {
            var movie = new Movie { Id = 1, Name = "Avatar" };
            _service.Setup(s => s.GetByIdAsync(1, default)).ReturnsAsync(movie);
            var controller = CreateController();

            var view = Assert.IsType<ViewResult>(await controller.Details(1, default));

            Assert.Same(movie, view.Model);
        }
    }
}
