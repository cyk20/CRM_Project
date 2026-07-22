using CRM.Entities.Common;
using CRM.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Models
{
    public class Sale : BaseEntity
    {
        public int QuoteId { get; set; }
        public Quote? Quote { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public  DateTime SaleDate { get; set; }
        public  Decimal TotalAmount { get; set; }
        public  PaymentStatus Status { get; set; }
        public  string? Notes{ get; set; }

    }
}
