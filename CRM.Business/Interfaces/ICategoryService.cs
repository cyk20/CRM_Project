using CRM.DTO.Category;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryReadDto?> GetByIdAsync(int id);
        Task<List<CategoryReadDto>> GetAllAsync();
        Task<CategoryReadDto> CreateAsync(CategoryCreateDto dto);
        Task UpdateAsync(CategoryUpdateDto dto);
        Task DeleteAsync(int id);
    }
}