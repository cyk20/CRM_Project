using CRM.DTO.User;

namespace CRM.Business.Interfaces
{
    public interface IUserService
    {
        Task<UserReadDto?> GetByIdAsync(int id);
        Task<List<UserReadDto>> GetAllAsync();
        Task<UserReadDto> CreateAsync(UserCreateDto dto);
        Task UpdateAsync(UserUpdateDto dto);
        Task DeleteAsync(int id);
    }
}