using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Opportunity;
using CRM.Entities.Models;

namespace CRM.Business.Services
{
    public class OpportunityService : IOpportunityService
    {
        private readonly IRepository<Opportunity> _opportunityRepository;

        public OpportunityService(IRepository<Opportunity> opportunityRepository)
        {
            _opportunityRepository = opportunityRepository;
        }

        public async Task<OpportunityReadDto> CreateAsync(OpportunityCreateDto dto)
        {
            var opportunity = new Opportunity
            {
                CustomerId = dto.CustomerId,
                OpportunityTitle = dto.OpportunityTitle,
                OpportunityDetail = dto.OpportunityDetail,
                EstimatedAmount = dto.EstimatedAmount,
                Status = dto.Status,
                Source = dto.Source,
                AssignedUserId = dto.AssignedUserId,
                ExpectedCloseDate = dto.ExpectedCloseDate
            };

            await _opportunityRepository.AddAsync(opportunity);
            await _opportunityRepository.SaveChangesAsync();

            return new OpportunityReadDto
            {
                Id = opportunity.Id,
                CustomerId = opportunity.CustomerId,
                OpportunityTitle = opportunity.OpportunityTitle,
                OpportunityDetail = opportunity.OpportunityDetail,
                EstimatedAmount = opportunity.EstimatedAmount,
                Status = opportunity.Status,
                Source = opportunity.Source,
                AssignedUserId = opportunity.AssignedUserId,
                ExpectedCloseDate = opportunity.ExpectedCloseDate,
                CreatedDate = opportunity.CreatedDate
            };
        }

        public async Task DeleteAsync(int id)
        {
            var opportunity = await _opportunityRepository.GetByIdAsync(id);

            if (opportunity == null)
            {
                throw new KeyNotFoundException("Fırsat bulunamadı.");
            }

            _opportunityRepository.Delete(opportunity);
            await _opportunityRepository.SaveChangesAsync();
        }

        public async Task<List<OpportunityReadDto>> GetAllAsync()
        {
            var opportunities = await _opportunityRepository.GetAllAsync();
            var result = new List<OpportunityReadDto>();

            foreach (var opportunity in opportunities)
            {
                result.Add(new OpportunityReadDto
                {
                    Id = opportunity.Id,
                    CustomerId = opportunity.CustomerId,
                    OpportunityTitle = opportunity.OpportunityTitle,
                    OpportunityDetail = opportunity.OpportunityDetail,
                    EstimatedAmount = opportunity.EstimatedAmount,
                    Status = opportunity.Status,
                    Source = opportunity.Source,
                    AssignedUserId = opportunity.AssignedUserId,
                    ExpectedCloseDate = opportunity.ExpectedCloseDate,
                    CreatedDate = opportunity.CreatedDate
                });
            }

            return result;
        }

        public async Task<OpportunityReadDto?> GetByIdAsync(int id)
        {
            var opportunity = await _opportunityRepository.GetByIdAsync(id);

            if (opportunity == null)
            {
                return null;
            }

            return new OpportunityReadDto
            {
                Id = opportunity.Id,
                CustomerId = opportunity.CustomerId,
                OpportunityTitle = opportunity.OpportunityTitle,
                OpportunityDetail = opportunity.OpportunityDetail,
                EstimatedAmount = opportunity.EstimatedAmount,
                Status = opportunity.Status,
                Source = opportunity.Source,
                AssignedUserId = opportunity.AssignedUserId,
                ExpectedCloseDate = opportunity.ExpectedCloseDate,
                CreatedDate = opportunity.CreatedDate
            };
        }

        public async Task UpdateAsync(OpportunityUpdateDto dto)
        {
            var opportunity = await _opportunityRepository.GetByIdAsync(dto.Id);

            if (opportunity == null)
            {
                throw new KeyNotFoundException("Fırsat bulunamadı.");
            }

            opportunity.CustomerId = dto.CustomerId;
            opportunity.OpportunityTitle = dto.OpportunityTitle;
            opportunity.OpportunityDetail = dto.OpportunityDetail;
            opportunity.EstimatedAmount = dto.EstimatedAmount;
            opportunity.Status = dto.Status;
            opportunity.Source = dto.Source;
            opportunity.AssignedUserId = dto.AssignedUserId;
            opportunity.ExpectedCloseDate = dto.ExpectedCloseDate;

            _opportunityRepository.Update(opportunity);
            await _opportunityRepository.SaveChangesAsync();
        }
    }
}