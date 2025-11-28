namespace CustomerTicketingSystem.DTOs.TicketDtos
{
    public class TicketDto
    {
        public int TicketId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Priority { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime CreatedDate { get; set; }

        public int CreatedBy { get; set; }
        public string? CreatorName { get; set; }

        public int? AssignedTo { get; set; }
        public string? AssigneeName { get; set; }
    }
}
