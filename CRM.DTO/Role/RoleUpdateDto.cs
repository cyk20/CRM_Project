using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DTO.Role
{
    public class RoleUpdateDto
    {
        public int Id { get; set; }
        public required string RoleName { get; set; }
        public string? RoleDesciption { get; set; }
    }
}
