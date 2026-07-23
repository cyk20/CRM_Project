using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DTO.User
{
    public class UserUpdateDto
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public string? Password { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
    }
}