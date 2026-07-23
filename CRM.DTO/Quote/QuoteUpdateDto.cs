using CRM.Entities.Enums;

namespace CRM.DTO.Quote
{
    public class QuoteUpdateDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int? OpportunityId { get; set; }
        public required string QuoteNumber { get; set; }
        public DateTime QuoteDate { get; set; }
        public DateTime? ValidUntilDate { get; set; }
        public decimal TotalAmount { get; set; }
        public QuoteStatus Status { get; set; }
    }
}