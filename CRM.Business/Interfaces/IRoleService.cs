using CRM.DTO.Customer;
using CRM.DTO.Role;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Interfaces
{
    public interface IRoleService
    {
        Task<RoleReadDto?> GetByIdAsync(int id);
        Task<List<RoleReadDto>> GetAllAsync();
        Task<RoleReadDto> CreateAsync(RoleCreateDto dto);
        Task UpdateAsync(RoleUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
