using CRM.DTO.SupportTicket;

namespace CRM.Business.Interfaces
{
    public interface ISupportTicketService
    {
        Task<SupportTicketReadDto?> GetByIdAsync(int id);
        Task<List<SupportTicketReadDto>> GetAllAsync();
        Task<SupportTicketReadDto> CreateAsync(SupportTicketCreateDto dto);
        Task UpdateAsync(SupportTicketUpdateDto dto);
        Task DeleteAsync(int id);
    }
}