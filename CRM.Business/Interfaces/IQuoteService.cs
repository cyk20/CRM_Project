using CRM.DTO.Quote;

namespace CRM.Business.Interfaces
{
    public interface IQuoteService
    {
        Task<QuoteReadDto?> GetByIdAsync(int id);
        Task<List<QuoteReadDto>> GetAllAsync();
        Task<QuoteReadDto> CreateAsync(QuoteCreateDto dto);
        Task UpdateAsync(QuoteUpdateDto dto);
        Task DeleteAsync(int id);
    }
}