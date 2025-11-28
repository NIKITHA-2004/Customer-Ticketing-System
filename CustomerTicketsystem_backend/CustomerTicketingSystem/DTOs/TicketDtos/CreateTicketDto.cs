using System.ComponentModel.DataAnnotations;

namespace CustomerTicketingSystem.DTOs.TicketDtos
{
    public class CreateTicketDto
    {
        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Required]
        [RegularExpression("Low|Medium|High", ErrorMessage = "Priority must be Low, Medium, or High")]
        public string Priority { get; set; } = "Medium";
    }
}
