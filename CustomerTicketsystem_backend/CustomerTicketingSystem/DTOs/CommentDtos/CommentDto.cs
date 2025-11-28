namespace CustomerTicketingSystem.DTOs.CommentDtos
{
    public class CommentDto
    {
        public int CommentId { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime CreatedDate { get; set; }
    }
}
