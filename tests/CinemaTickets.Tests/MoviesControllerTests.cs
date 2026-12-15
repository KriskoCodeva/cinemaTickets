using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CinemaTickets.Tests
{
    public class MoviesControllerTests
    {
        [Fact]
        public async Task Details_ShouldReturnNotFound_WhenMovieDoesNotExist()
        {
            // Arrange
            var mockService = new Mock<IMoviesService>();

            mockService
                .Setup(s => s.GetById(It.IsAny<int>()))
                .ReturnsAsync((Movie)null!);

            var controller = new MoviesController(mockService.Object);

            // Act
            var result = await controller.Details(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}