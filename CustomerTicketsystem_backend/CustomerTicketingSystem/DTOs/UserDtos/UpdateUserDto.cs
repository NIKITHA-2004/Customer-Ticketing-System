using System.ComponentModel.DataAnnotations;

namespace CustomerTicketingSystem.DTOs.UserDto
{
    public class UpdateUserDto
    {
        [Required]
        public bool IsActive { get; set; }
    }
}
