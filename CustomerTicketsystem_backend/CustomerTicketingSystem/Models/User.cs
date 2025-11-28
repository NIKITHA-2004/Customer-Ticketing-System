using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CustomerTicketingSystem.Authentication;

namespace CustomerTicketingSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string IdentityUserId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = "";

        [Required, MinLength(6, ErrorMessage = "Password must be at least 6 characters long")]
        public string PasswordHash { get; set; } = "";

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = "Customer";
        public bool IsActive { get; set; } = true;

        [JsonIgnore]
        public ICollection<Ticket>? CreatedTickets { get; set; }
        [JsonIgnore]
        public ICollection<Ticket>? AssignedTickets { get; set; }
        [JsonIgnore]
        public ICollection<Comment>? Comments { get; set; }
        [JsonIgnore]
        public ApplicationUser IdentityUser { get; set; }
    }
}
