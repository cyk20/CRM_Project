using CRM.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DTO.Product
{
    public class ProductUpdateDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public required string ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatRate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
