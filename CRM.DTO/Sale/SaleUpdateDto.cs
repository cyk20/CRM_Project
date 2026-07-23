using CRM.Entities.Enums;

namespace CRM.DTO.Sale
{
    public class SaleUpdateDto
    {
        public int Id { get; set; }
        public int QuoteId { get; set; }
        public int CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentStatus Status { get; set; }
        public string? Notes { get; set; }
    }
}