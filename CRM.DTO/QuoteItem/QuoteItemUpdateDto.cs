namespace CRM.DTO.QuoteItem
{
    public class QuoteItemUpdateDto
    {
        public int Id { get; set; }
        public int QuoteId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal VatRate { get; set; }
        public decimal LineTotal { get; set; }
    }
}