using CRM.DTO.Company;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyReadDto?> GetByIdAsync(int id);
        Task<List<CompanyReadDto>> GetAllAsync();
        Task<CompanyReadDto> CreateAsync(CompanyCreateDto dto);
        Task UpdateAsync(CompanyUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
