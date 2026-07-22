using CRM.Entities.Common;
using CRM.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Models
{
    public class SupportTicket: AuditableEntity
    {
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public required string Subject { get; set; }
        public required string Description { get; set; }
        public  TicketPriority Priority { get; set; }
        public  TicketStatus Status { get; set; }
        public int? AssignedUserId { get; set; }
        public User? AssignedUser { get; set; }
    }
}
