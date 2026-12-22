using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models.Forms
{
    // What the actor and producer forms are allowed to send.
    public class PersonFormModel
    {
        public int Id { get; set; }

        [Display(Name = "Profile Picture")]
        [Required(ErrorMessage = "Profile Picture is required")]
        public string ProfilePictureURL { get; set; } = string.Empty;

        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Full Name must be between 3 and 50 chars")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Biography")]
        [Required(ErrorMessage = "Biography is required")]
        public string Bio { get; set; } = string.Empty;

        // Database record -> form
        public static PersonFormModel From(Person person) => new()
        {
            Id = person.Id,
            ProfilePictureURL = person.ProfilePictureURL,
            FullName = person.FullName,
            Bio = person.Bio
        };

        // Form -> database record
        public void CopyTo(Person person)
        {
            person.ProfilePictureURL = ProfilePictureURL;
            person.FullName = FullName;
            person.Bio = Bio;
        }
    }
}
