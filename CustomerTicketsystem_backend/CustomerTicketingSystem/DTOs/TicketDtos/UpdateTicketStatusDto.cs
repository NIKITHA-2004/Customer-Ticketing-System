using System.ComponentModel.DataAnnotations;

namespace CustomerTicketingSystem.DTOs.TicketDto
{
    public class UpdateTicketStatusDto
    {
        [Required]
        [RegularExpression("Assigned|In Progress|Resolved|Closed",
            ErrorMessage = "Invalid status value")]
        public string Status { get; set; }
    }
}
