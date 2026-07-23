using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Activity;
using CRM.Entities.Models;

namespace CRM.Business.Services
{
    public class ActivityService : IActivityService
    {
        private readonly IRepository<Activity> _activityRepository;

        public ActivityService(IRepository<Activity> activityRepository)
        {
            _activityRepository = activityRepository;
        }

        public async Task<ActivityReadDto> CreateAsync(ActivityCreateDto dto)
        {
            var activity = new Activity
            {
                CustomerId = dto.CustomerId,
                OpportunityId = dto.OpportunityId,
                CreatedByUserId = dto.CreatedByUserId,
                Subject = dto.Subject,
                Description = dto.Description,
                ActivityDate = dto.ActivityDate,
                Type = dto.Type,
                Status = dto.Status
            };

            await _activityRepository.AddAsync(activity);
            await _activityRepository.SaveChangesAsync();

            return new ActivityReadDto
            {
                Id = activity.Id,
                CustomerId = activity.CustomerId,
                OpportunityId = activity.OpportunityId,
                CreatedByUserId = activity.CreatedByUserId,
                Subject = activity.Subject,
                Description = activity.Description,
                ActivityDate = activity.ActivityDate,
                Type = activity.Type,
                Status = activity.Status
            };
        }

        public async Task DeleteAsync(int id)
        {
            var activity = await _activityRepository.GetByIdAsync(id);

            if (activity == null)
            {
                throw new KeyNotFoundException("Aktivite bulunamadı.");
            }

            _activityRepository.Delete(activity);
            await _activityRepository.SaveChangesAsync();
        }

        public async Task<List<ActivityReadDto>> GetAllAsync()
        {
            var activities = await _activityRepository.GetAllAsync();
            var result = new List<ActivityReadDto>();

            foreach (var activity in activities)
            {
                result.Add(new ActivityReadDto
                {
                    Id = activity.Id,
                    CustomerId = activity.CustomerId,
                    OpportunityId = activity.OpportunityId,
                    CreatedByUserId = activity.CreatedByUserId,
                    Subject = activity.Subject,
                    Description = activity.Description,
                    ActivityDate = activity.ActivityDate,
                    Type = activity.Type,
                    Status = activity.Status
                });
            }

            return result;
        }

        public async Task<ActivityReadDto?> GetByIdAsync(int id)
        {
            var activity = await _activityRepository.GetByIdAsync(id);

            if (activity == null)
            {
                return null;
            }

            return new ActivityReadDto
            {
                Id = activity.Id,
                CustomerId = activity.CustomerId,
                OpportunityId = activity.OpportunityId,
                CreatedByUserId = activity.CreatedByUserId,
                Subject = activity.Subject,
                Description = activity.Description,
                ActivityDate = activity.ActivityDate,
                Type = activity.Type,
                Status = activity.Status
            };
        }

        public async Task UpdateAsync(ActivityUpdateDto dto)
        {
            var activity = await _activityRepository.GetByIdAsync(dto.Id);

            if (activity == null)
            {
                throw new KeyNotFoundException("Aktivite bulunamadı.");
            }

            activity.CustomerId = dto.CustomerId;
            activity.OpportunityId = dto.OpportunityId;
            activity.CreatedByUserId = dto.CreatedByUserId;
            activity.Subject = dto.Subject;
            activity.Description = dto.Description;
            activity.ActivityDate = dto.ActivityDate;
            activity.Type = dto.Type;
            activity.Status = dto.Status;

            _activityRepository.Update(activity);
            await _activityRepository.SaveChangesAsync();
        }
    }
}