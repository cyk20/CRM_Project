using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Entities.Common
{
    public abstract class AuditableEntity : BaseEntity
    {
        public DateTime CreatedDate { get; set; }
    }
}
