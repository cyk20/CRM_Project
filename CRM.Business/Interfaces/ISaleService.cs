using CRM.DTO.Sale;

namespace CRM.Business.Interfaces
{
    public interface ISaleService
    {
        Task<SaleReadDto?> GetByIdAsync(int id);
        Task<List<SaleReadDto>> GetAllAsync();
        Task<SaleReadDto> CreateAsync(SaleCreateDto dto);
        Task UpdateAsync(SaleUpdateDto dto);
        Task DeleteAsync(int id);
    }
}