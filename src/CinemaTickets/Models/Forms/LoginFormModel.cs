using System.ComponentModel.DataAnnotations;

namespace cinemaTickets.Models.Forms
{
    public class LoginFormModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // The page to open after a successful login.
        public string? ReturnUrl { get; set; }
    }
}
