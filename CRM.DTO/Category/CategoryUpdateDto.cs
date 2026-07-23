using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.DTO.Category
{
    public class CategoryUpdateDto
    {
        public int Id { get; set; }
        public required string CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public bool IsActive { get; set; }
    }
}
