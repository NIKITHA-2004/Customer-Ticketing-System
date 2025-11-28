using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CustomerTicketingSystem.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters.")]
        public string Message { get; set; } = "";

        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public Ticket? Ticket { get; set; }
        [JsonIgnore]
        public User? User { get; set; }
    }
}
