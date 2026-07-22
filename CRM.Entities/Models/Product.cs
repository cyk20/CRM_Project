using CRM.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CRM.Entities.Models
{
    public class Product : AuditableEntity, IActivatable
    {
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public required string ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatRate { get; set; }
        public bool IsActive { get; set; }

    }
}
