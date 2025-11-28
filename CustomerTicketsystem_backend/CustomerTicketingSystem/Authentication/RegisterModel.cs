using System.ComponentModel.DataAnnotations;

namespace CustomerTicketingSystem.Authentication
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Role is required")]
        [RegularExpression("Admin|Agent|Customer", ErrorMessage = "Role must be Admin, Agent, or Customer")]
        public string Role { get; set; } = "Customer";

        public bool IsActive { get; set; } = true;
    }
}
