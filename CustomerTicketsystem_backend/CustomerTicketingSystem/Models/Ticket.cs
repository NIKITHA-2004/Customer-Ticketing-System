using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CustomerTicketingSystem.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(300, ErrorMessage = "Title cannot exceed 300 characters.")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Priority is required.")]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; } = "New";
        public int CreatedBy { get; set; }
        public int? AssignedTo { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? AssignedDate { get; set; }
        public User? Creator { get; set; }
        public User? Assignee { get; set; }

        [JsonIgnore]
        public ICollection<Comment>? Comments { get; set; }
    }
}
