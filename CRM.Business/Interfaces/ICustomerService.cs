using CRM.DTO.Customer;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerReadDto?> GetByIdAsync(int id);
        Task<List<CustomerReadDto>> GetAllAsync();
        Task<CustomerReadDto> CreateAsync(CustomerCreateDto dto);
        Task UpdateAsync(CustomerUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
