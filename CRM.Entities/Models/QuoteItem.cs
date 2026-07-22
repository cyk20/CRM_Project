using CRM.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Models
{
    public class QuoteItem: BaseEntity
    {
        public int QuoteId { get; set; }
        public Quote? Quote { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal VatRate { get; set; }
        public decimal LineTotal { get; set; }
    }
}
