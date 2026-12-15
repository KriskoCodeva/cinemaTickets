
using cinemaTickets.Data;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;
using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CinemaTickets.Tests
{
    public class ProducersServiceTests
    {
        [Fact]
        public async Task Delete_ShouldDeleteProducer_WithoutDeletingActorWithSameId()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            await using var context = new ApplicationDbContext(options);

            var actor = new Actor
            {
                Id = 1,
                FullName = "Test Actor",
                Bio = "Test Biography",
                ProfilePictureURL = "actor.jpg"
            };

            var producer = new Producer
            {
                Id = 1,
                FullName = "Test Producer",
                Bio = "Test Biography",
                ProfilePictureURL = "producer.jpg"
            };

            context.Actors.Add(actor);
            context.Producers.Add(producer);
            await context.SaveChangesAsync();

            var service = new ProducersService(context);

            // Act
            await service.Delete(1);

            // Assert
            Assert.Null(await context.Producers.FindAsync(1));
            Assert.NotNull(await context.Actors.FindAsync(1));
        }


        public class MoviesControllerTests
{
    private readonly Mock<IMoviesService> _mockService;
    private readonly MoviesController _controller;

    public MoviesControllerTests()
    {
        _mockService = new Mock<IMoviesService>();
        _controller = new MoviesController(_mockService.Object);
    }

    [Fact]
    public async Task Index_ShouldReturnViewWithMovies()
    {
        var movies = new List<Movie>
        {
            new Movie { Id = 1, Name = "Test Movie" }
        };

        _mockService.Setup(s => s.GetAll())
            .ReturnsAsync(movies);

        var result = await _controller.Index();

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Movie>>(viewResult.Model);

        Assert.Single(model);
    }
    [Fact]
    public async Task Filter_ShouldReturnMatchingMovies()
    {
        var movies = new List<Movie>
        {
        new Movie { Id = 1, Name = "Avatar", Description = "Science fiction" },
        new Movie { Id = 2, Name = "Titanic", Description = "Romance" }
        };

        _mockService.Setup(s => s.GetAll())
        .ReturnsAsync(movies);

        var result = await _controller.Filter("Avatar");

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<Movie>>(viewResult.Model);

        Assert.Single(model);
        Assert.Equal("Avatar", model.First().Name);




        
    }

    [Fact]
    public async Task Details_ShouldReturnMovie()
    {
        var movie = new Movie
        {
        Id = 1,
        Name = "Avatar",
        Description = "Science fiction"
        };

        _mockService.Setup(s => s.GetById(1))
        .ReturnsAsync(movie);

        var result = await _controller.Details(1);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<Movie>(viewResult.Model);

        Assert.Equal(1, model.Id);
        Assert.Equal("Avatar", model.Name);
    }


    public class ActorsControllerTests
{
    [Fact]
    public void Create_ShouldReturnSameView_WhenModelStateIsInvalid()
    {
        // Arrange
        var mockService = new Mock<IActorsService>();
        var controller = new ActorsController(mockService.Object);

        var actor = new Actor
        {
            FullName = "",
            ProfilePictureURL = "actor.jpg",
            Bio = "Test biography"
        };

        controller.ModelState.AddModelError("FullName", "Required");

        // Act
        var result = controller.Create(actor);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal(actor, viewResult.Model);
        mockService.Verify(s => s.Add(It.IsAny<Actor>()), Times.Never);
    }
}



}
    
     }

}
