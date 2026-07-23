using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DTO.Company
{
    public class CompanyUpdateDto
    {
        public int Id { get; set; }
        public required string CompanyName { get; set; }
        public string? TaxNumber { get; set; }
        public string? TaxOffice { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? City { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }
    }
}
