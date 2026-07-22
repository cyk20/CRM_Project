using CRM.Entities.Common;
using CRM.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Models
{
    public class Opportunity : AuditableEntity
    {
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public required string OpportunityTitle {  get; set; }
        public string? OpportunityDetail { get; set; }
        public decimal? EstimatedAmount { get; set; }
        public OpportunityStatus Status { get; set; }
        public string? Source { get; set; }
        public int AssignedUserId { get; set; }
        public User? AssignedUser { get; set; }
        public DateTime? ExpectedCloseDate { get; set; }


    }
}
