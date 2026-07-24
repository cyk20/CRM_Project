using CRM.DTO.Activity;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Web.Controllers
{
    public class ActivityController : Controller
    {
        private readonly ApiClient<ActivityReadDto, ActivityCreateDto, ActivityUpdateDto> _activityClient;

        public ActivityController(ApiClient<ActivityReadDto, ActivityCreateDto, ActivityUpdateDto> activityClient)
        {
            _activityClient = activityClient;
        }

        public async Task<IActionResult> Index()
        {
            var activities = await _activityClient.GetAllAsync();
            return View(activities);
        }
    }
}