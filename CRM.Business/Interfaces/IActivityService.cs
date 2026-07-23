using CRM.DTO.Activity;

namespace CRM.Business.Interfaces
{
    public interface IActivityService
    {
        Task<ActivityReadDto?> GetByIdAsync(int id);
        Task<List<ActivityReadDto>> GetAllAsync();
        Task<ActivityReadDto> CreateAsync(ActivityCreateDto dto);
        Task UpdateAsync(ActivityUpdateDto dto);
        Task DeleteAsync(int id);
    }
}