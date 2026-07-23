using CRM.Entities.Enums;

namespace CRM.DTO.Activity
{
    public class ActivityUpdateDto
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public int? OpportunityId { get; set; }
        public int CreatedByUserId { get; set; }
        public required string Subject { get; set; }
        public string? Description { get; set; }
        public DateTime ActivityDate { get; set; }
        public ActivityType Type { get; set; }
        public ActivityStatus Status { get; set; }
    }
}