using CRM.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DTO.Customer
{
    public class CustomerReadDto
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Source { get; set; }
        public int? CompanyId { get; set; }
        public int? AssignedUserId { get; set; }
        public CustomerStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
