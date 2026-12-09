using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CinemaTickets.Tests;

public class ActorControllerTests
{
    [Fact]
    public async Task Missing_details_returns_404()
    {
        var service = new Mock<IActorsService>();
        service.Setup(s => s.GetById(99)).ReturnsAsync((Actor)null!);
        var controller = new ActorsController(service.Object);
        Assert.IsType<NotFoundResult>(await controller.Details(99));
    }

    [Fact]
    public void Invalid_create_redisplays_form_without_saving()
    {
        var service = new Mock<IActorsService>(MockBehavior.Strict);
        var controller = new ActorsController(service.Object);
        controller.ModelState.AddModelError("FullName", "Required");
        var actor = new Actor();
        var result = Assert.IsType<ViewResult>(controller.Create(actor));
        Assert.Same(actor, result.Model);
        service.VerifyNoOtherCalls();
    }
}
