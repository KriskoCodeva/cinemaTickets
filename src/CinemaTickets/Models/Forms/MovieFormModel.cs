using cinemaTickets.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models.Forms
{
    public class MovieFormModel : IValidatableObject
    {
        public int Id { get; set; }

        [Display(Name = "Movie Name")]
        [Required(ErrorMessage = "Movie name is required")]
        [StringLength(100, ErrorMessage = "Movie name can be up to 100 chars")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Movie description is required")]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 1000, ErrorMessage = "Price must be between 0.01 and 1000")]
        public decimal Price { get; set; }

        [Display(Name = "Poster")]
        [Required(ErrorMessage = "Poster is required")]
        public string ImageURL { get; set; } = string.Empty;

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7);

        [Display(Name = "Category")]
        [EnumDataType(typeof(MovieCategory), ErrorMessage = "Choose a category")]
        public MovieCategory MovieCategory { get; set; } = MovieCategory.Action;

        [Display(Name = "Cinema")]
        [Range(1, int.MaxValue, ErrorMessage = "Choose a cinema")]
        public int CinemaId { get; set; }

        [Display(Name = "Producer")]
        [Range(1, int.MaxValue, ErrorMessage = "Choose a producer")]
        public int ProducerId { get; set; }

        [Display(Name = "Actors")]
        public List<int> ActorIds { get; set; } = new();

        // A rule that needs two fields cannot be a simple attribute.
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate <= StartDate)
            {
                yield return new ValidationResult("End Date must be after Start Date", new[] { nameof(EndDate) });
            }
        }

        public static MovieFormModel From(Movie movie) => new()
        {
            Id = movie.Id,
            Name = movie.Name,
            Description = movie.Description,
            Price = movie.Price,
            ImageURL = movie.ImageURL,
            StartDate = movie.StartDate,
            EndDate = movie.EndDate,
            MovieCategory = movie.MovieCategory,
            CinemaId = movie.CinemaId,
            ProducerId = movie.ProducerId,
            ActorIds = movie.ActorsMovies.Select(am => am.ActorId).ToList()
        };

        public void CopyTo(Movie movie)
        {
            movie.Name = Name;
            movie.Description = Description;
            movie.Price = Price;
            movie.ImageURL = ImageURL;
            movie.StartDate = StartDate;
            movie.EndDate = EndDate;
            movie.MovieCategory = MovieCategory;
            movie.CinemaId = CinemaId;
            movie.ProducerId = ProducerId;
        }
    }
}
