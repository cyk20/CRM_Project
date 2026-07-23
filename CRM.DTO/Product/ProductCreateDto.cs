using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DTO.Product
{
    public class ProductCreateDto
    {
        public int CategoryId { get; set; }
        public required string ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatRate { get; set; }
        public bool IsActive { get; set; }
    }
}
