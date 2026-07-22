using CRM.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CRM.Entities.Models
{
    public class Role:BaseEntity
    {
        public required string RoleName { get; set; }
        public string? RoleDesciption { get; set; }
    }
}
