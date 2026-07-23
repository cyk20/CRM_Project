using CRM.DTO.Opportunity;

namespace CRM.Business.Interfaces
{
    public interface IOpportunityService
    {
        Task<OpportunityReadDto?> GetByIdAsync(int id);
        Task<List<OpportunityReadDto>> GetAllAsync();
        Task<OpportunityReadDto> CreateAsync(OpportunityCreateDto dto);
        Task UpdateAsync(OpportunityUpdateDto dto);
        Task DeleteAsync(int id);
    }
}