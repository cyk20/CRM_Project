using CRM.DTO.QuoteItem;

namespace CRM.Business.Interfaces
{
    public interface IQuoteItemService
    {
        Task<QuoteItemReadDto?> GetByIdAsync(int id);
        Task<List<QuoteItemReadDto>> GetAllAsync();
        Task<QuoteItemReadDto> CreateAsync(QuoteItemCreateDto dto);
        Task UpdateAsync(QuoteItemUpdateDto dto);
        Task DeleteAsync(int id);
    }
}