using cinemaTickets.Controllers;
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using cinemaTickets.Models.Forms;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CinemaTickets.Tests
{
    public class ActorsControllerTests
    {
        private readonly Mock<IEntityService<Actor>> _service = new();

        [Fact]
        public async Task Details_ReturnsNotFound_WhenActorDoesNotExist()
        {
            var controller = new ActorsController(_service.Object);

            Assert.IsType<NotFoundResult>(await controller.Details(999, default));
        }

        [Fact]
        public async Task Create_ShowsSameForm_WhenModelStateIsInvalid()
        {
            var controller = new ActorsController(_service.Object);
            controller.ModelState.AddModelError("FullName", "Required");
            var form = new PersonFormModel();

            var view = Assert.IsType<ViewResult>(await controller.Create(form, default));

            Assert.Same(form, view.Model);
            _service.Verify(s => s.AddAsync(It.IsAny<Actor>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Edit_ReturnsBadRequest_WhenIdsAreDifferent()
        {
            var controller = new ActorsController(_service.Object);

            Assert.IsType<BadRequestResult>(await controller.Edit(1, new PersonFormModel { Id = 2 }, default));
            _service.Verify(s => s.UpdateAsync(It.IsAny<Actor>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
