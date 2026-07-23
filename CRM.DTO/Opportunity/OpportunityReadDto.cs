using CRM.Entities.Enums;

namespace CRM.DTO.Opportunity
{
    public class OpportunityReadDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public required string OpportunityTitle { get; set; }
        public string? OpportunityDetail { get; set; }
        public decimal? EstimatedAmount { get; set; }
        public OpportunityStatus Status { get; set; }
        public string? Source { get; set; }
        public int AssignedUserId { get; set; }
        public DateTime? ExpectedCloseDate { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}