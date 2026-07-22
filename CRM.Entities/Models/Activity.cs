using CRM.Entities.Common;
using CRM.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Models
{
    public class Activity : BaseEntity
    {
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int? OpportunityId { get; set; }
        public Opportunity? Opportunity { get; set; }
        public int CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
        public required string Subject { get; set; }
        public string? Description { get; set; }
        public DateTime ActivityDate { get; set; }
        public ActivityType Type { get; set; }
        public ActivityStatus Status { get; set; }
    }
}
