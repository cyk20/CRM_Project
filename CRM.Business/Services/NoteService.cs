using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Note;
using CRM.Entities.Models;

namespace CRM.Business.Services
{
    public class NoteService : INoteService
    {
        private readonly IRepository<Note> _noteRepository;

        public NoteService(IRepository<Note> noteRepository)
        {
            _noteRepository = noteRepository;
        }

        public async Task<NoteReadDto> CreateAsync(NoteCreateDto dto)
        {
            var note = new Note
            {
                CustomerId = dto.CustomerId,
                CompanyId = dto.CompanyId,
                OpportunityId = dto.OpportunityId,
                NoteTitle = dto.NoteTitle,
                NoteContent = dto.NoteContent,
                CreatedByUserId = dto.CreatedByUserId
            };

            await _noteRepository.AddAsync(note);
            await _noteRepository.SaveChangesAsync();

            return new NoteReadDto
            {
                Id = note.Id,
                CustomerId = note.CustomerId,
                CompanyId = note.CompanyId,
                OpportunityId = note.OpportunityId,
                NoteTitle = note.NoteTitle,
                NoteContent = note.NoteContent,
                CreatedByUserId = note.CreatedByUserId,
                CreatedDate = note.CreatedDate
            };
        }

        public async Task DeleteAsync(int id)
        {
            var note = await _noteRepository.GetByIdAsync(id);

            if (note == null)
            {
                throw new KeyNotFoundException("Not bulunamadı.");
            }

            _noteRepository.Delete(note);
            await _noteRepository.SaveChangesAsync();
        }

        public async Task<List<NoteReadDto>> GetAllAsync()
        {
            var notes = await _noteRepository.GetAllAsync();
            var result = new List<NoteReadDto>();

            foreach (var note in notes)
            {
                result.Add(new NoteReadDto
                {
                    Id = note.Id,
                    CustomerId = note.CustomerId,
                    CompanyId = note.CompanyId,
                    OpportunityId = note.OpportunityId,
                    NoteTitle = note.NoteTitle,
                    NoteContent = note.NoteContent,
                    CreatedByUserId = note.CreatedByUserId,
                    CreatedDate = note.CreatedDate
                });
            }

            return result;
        }

        public async Task<NoteReadDto?> GetByIdAsync(int id)
        {
            var note = await _noteRepository.GetByIdAsync(id);

            if (note == null)
            {
                return null;
            }

            return new NoteReadDto
            {
                Id = note.Id,
                CustomerId = note.CustomerId,
                CompanyId = note.CompanyId,
                OpportunityId = note.OpportunityId,
                NoteTitle = note.NoteTitle,
                NoteContent = note.NoteContent,
                CreatedByUserId = note.CreatedByUserId,
                CreatedDate = note.CreatedDate
            };
        }

        public async Task UpdateAsync(NoteUpdateDto dto)
        {
            var note = await _noteRepository.GetByIdAsync(dto.Id);

            if (note == null)
            {
                throw new KeyNotFoundException("Not bulunamadı.");
            }

            note.CustomerId = dto.CustomerId;
            note.CompanyId = dto.CompanyId;
            note.OpportunityId = dto.OpportunityId;
            note.NoteTitle = dto.NoteTitle;
            note.NoteContent = dto.NoteContent;
            note.CreatedByUserId = dto.CreatedByUserId;

            _noteRepository.Update(note);
            await _noteRepository.SaveChangesAsync();
        }
    }
}