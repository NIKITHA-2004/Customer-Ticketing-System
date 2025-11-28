using System.ComponentModel.DataAnnotations;

namespace CustomerTicketingSystem.DTOs.CommentDto
{
    public class CreateCommentDto
    {
        [Required]
        public int TicketId { get; set; }

        [Required]
        public string Message { get; set; } = "";
    }
}
