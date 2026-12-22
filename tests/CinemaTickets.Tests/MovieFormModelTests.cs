using cinemaTickets.Models.Forms;
using System.ComponentModel.DataAnnotations;

namespace CinemaTickets.Tests
{
    public class MovieFormModelTests
    {
        private static MovieFormModel ValidForm() => new()
        {
            Name = "Life",
            Description = "A space station story",
            ImageURL = "/images/movies/life.svg",
            Price = 12.50m,
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 2),
            CinemaId = 1,
            ProducerId = 1
        };

        private static List<string> InvalidFields(MovieFormModel form)
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(form, new ValidationContext(form), results, validateAllProperties: true);
            return results.SelectMany(r => r.MemberNames).ToList();
        }

        [Fact]
        public void ValidForm_HasNoErrors()
        {
            Assert.Empty(InvalidFields(ValidForm()));
        }

        [Fact]
        public void EndDate_MustBeAfterStartDate()
        {
            var form = ValidForm();
            form.EndDate = form.StartDate;

            Assert.Equal(new[] { "EndDate" }, InvalidFields(form));
        }

        [Fact]
        public void EmptyNameAndZeroPrice_AreNotAllowed()
        {
            var form = ValidForm();
            form.Name = "";
            form.Price = 0;

            Assert.Equal(new[] { "Name", "Price" }, InvalidFields(form));
        }
    }
}
