using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models.Forms
{
    public class CinemaFormModel
    {
        public int Id { get; set; }

        [Display(Name = "Cinema Logo")]
        [Required(ErrorMessage = "Cinema logo is required")]
        public string Logo { get; set; } = string.Empty;

        [Display(Name = "Cinema Name")]
        [Required(ErrorMessage = "Cinema name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cinema description is required")]
        public string Description { get; set; } = string.Empty;

        public static CinemaFormModel From(Cinema cinema) => new()
        {
            Id = cinema.Id,
            Logo = cinema.Logo,
            Name = cinema.Name,
            Description = cinema.Description
        };

        public void CopyTo(Cinema cinema)
        {
            cinema.Logo = Logo;
            cinema.Name = Name;
            cinema.Description = Description;
        }
    }
}
