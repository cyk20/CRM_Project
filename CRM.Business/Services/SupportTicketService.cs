using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.SupportTicket;
using CRM.Entities.Models;

namespace CRM.Business.Services
{
    public class SupportTicketService : ISupportTicketService
    {
        private readonly IRepository<SupportTicket> _supportTicketRepository;

        public SupportTicketService(IRepository<SupportTicket> supportTicketRepository)
        {
            _supportTicketRepository = supportTicketRepository;
        }

        public async Task<SupportTicketReadDto> CreateAsync(SupportTicketCreateDto dto)
        {
            var supportTicket = new SupportTicket
            {
                CustomerId = dto.CustomerId,
                Subject = dto.Subject,
                Description = dto.Description,
                Priority = dto.Priority,
                Status = dto.Status,
                AssignedUserId = dto.AssignedUserId
            };

            await _supportTicketRepository.AddAsync(supportTicket);
            await _supportTicketRepository.SaveChangesAsync();

            return new SupportTicketReadDto
            {
                Id = supportTicket.Id,
                CustomerId = supportTicket.CustomerId,
                Subject = supportTicket.Subject,
                Description = supportTicket.Description,
                Priority = supportTicket.Priority,
                Status = supportTicket.Status,
                AssignedUserId = supportTicket.AssignedUserId,
                CreatedDate = supportTicket.CreatedDate
            };
        }

        public async Task DeleteAsync(int id)
        {
            var supportTicket = await _supportTicketRepository.GetByIdAsync(id);

            if (supportTicket == null)
            {
                throw new KeyNotFoundException("Destek talebi bulunamadı.");
            }

            _supportTicketRepository.Delete(supportTicket);
            await _supportTicketRepository.SaveChangesAsync();
        }

        public async Task<List<SupportTicketReadDto>> GetAllAsync()
        {
            var supportTickets = await _supportTicketRepository.GetAllAsync();
            var result = new List<SupportTicketReadDto>();

            foreach (var supportTicket in supportTickets)
            {
                result.Add(new SupportTicketReadDto
                {
                    Id = supportTicket.Id,
                    CustomerId = supportTicket.CustomerId,
                    Subject = supportTicket.Subject,
                    Description = supportTicket.Description,
                    Priority = supportTicket.Priority,
                    Status = supportTicket.Status,
                    AssignedUserId = supportTicket.AssignedUserId,
                    CreatedDate = supportTicket.CreatedDate
                });
            }

            return result;
        }

        public async Task<SupportTicketReadDto?> GetByIdAsync(int id)
        {
            var supportTicket = await _supportTicketRepository.GetByIdAsync(id);

            if (supportTicket == null)
            {
                return null;
            }

            return new SupportTicketReadDto
            {
                Id = supportTicket.Id,
                CustomerId = supportTicket.CustomerId,
                Subject = supportTicket.Subject,
                Description = supportTicket.Description,
                Priority = supportTicket.Priority,
                Status = supportTicket.Status,
                AssignedUserId = supportTicket.AssignedUserId,
                CreatedDate = supportTicket.CreatedDate
            };
        }

        public async Task UpdateAsync(SupportTicketUpdateDto dto)
        {
            var supportTicket = await _supportTicketRepository.GetByIdAsync(dto.Id);

            if (supportTicket == null)
            {
                throw new KeyNotFoundException("Destek talebi bulunamadı.");
            }

            supportTicket.CustomerId = dto.CustomerId;
            supportTicket.Subject = dto.Subject;
            supportTicket.Description = dto.Description;
            supportTicket.Priority = dto.Priority;
            supportTicket.Status = dto.Status;
            supportTicket.AssignedUserId = dto.AssignedUserId;

            _supportTicketRepository.Update(supportTicket);
            await _supportTicketRepository.SaveChangesAsync();
        }
    }
}