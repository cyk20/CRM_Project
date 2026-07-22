using CRM.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Models
{
    public class Note: AuditableEntity
    {
        public int? CustomerId { get; set; }
        public Customer? Customer{ get; set; }
        public int? CompanyId { get; set; }
        public  Company? Company { get; set; }
        public int? OpportunityId { get; set; }
        public Opportunity? Opportunity { get; set; }
        public string? NoteTitle { get; set; }
        public required string NoteContent { get; set; }

        public int CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }

    }
}
