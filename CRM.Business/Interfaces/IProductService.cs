using CRM.DTO.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Interfaces
{
    public interface IProductService
    {
        Task<ProductReadDto?> GetByIdAsync(int id);
        Task<List<ProductReadDto>> GetAllAsync();
        Task<ProductReadDto> CreateAsync(ProductCreateDto dto);
        Task UpdateAsync(ProductUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
