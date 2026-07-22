using CRM.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CRM.Entities.Models
{
    public class Category: BaseEntity, IActivatable
    {
        public required string CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public bool IsActive { get; set; }
    }
}
