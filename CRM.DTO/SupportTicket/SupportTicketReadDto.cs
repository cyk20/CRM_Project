using CRM.Entities.Enums;

namespace CRM.DTO.SupportTicket
{
    public class SupportTicketReadDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public required string Subject { get; set; }
        public required string Description { get; set; }
        public TicketPriority Priority { get; set; }
        public TicketStatus Status { get; set; }
        public int? AssignedUserId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}