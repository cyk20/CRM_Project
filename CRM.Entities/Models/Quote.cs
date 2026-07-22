using CRM.Entities.Common;
using CRM.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Models
{
    public class Quote: BaseEntity
    {
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int? OpportunityId { get; set; }
        public Opportunity? Opportunity { get; set; }
        public required string QuoteNumber { get; set; }
        public DateTime QuoteDate { get; set; }
        public DateTime? ValidUntilDate { get; set; }
        public decimal TotalAmount { get; set; }
        public QuoteStatus Status { get; set; }
    }
}
