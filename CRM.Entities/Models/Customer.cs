using CRM.Entities.Common;
using CRM.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CRM.Entities.Models
{
    public class Customer: AuditableEntity
    {
        public required string FirstName { get; set; }
        public required string LastName  { get; set; }
        public required string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Source { get; set; }
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        public int? AssignedUserId { get; set; }
        public User? AssignedUser { get; set; }
        public CustomerStatus Status { get; set; }
    }
}
