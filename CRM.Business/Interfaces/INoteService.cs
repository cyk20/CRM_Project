using CRM.DTO.Note;

namespace CRM.Business.Interfaces
{
    public interface INoteService
    {
        Task<NoteReadDto?> GetByIdAsync(int id);
        Task<List<NoteReadDto>> GetAllAsync();
        Task<NoteReadDto> CreateAsync(NoteCreateDto dto);
        Task UpdateAsync(NoteUpdateDto dto);
        Task DeleteAsync(int id);
    }
}