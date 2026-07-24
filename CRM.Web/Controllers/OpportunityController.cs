using CRM.DTO.Opportunity;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Web.Controllers
{
    public class OpportunityController : Controller
    {
        private readonly ApiClient<OpportunityReadDto, OpportunityCreateDto, OpportunityUpdateDto> _opportunityClient;

        public OpportunityController(ApiClient<OpportunityReadDto, OpportunityCreateDto, OpportunityUpdateDto> opportunityClient)
        {
            _opportunityClient = opportunityClient;
        }

        public async Task<IActionResult> Index()
        {
            var opportunities = await _opportunityClient.GetAllAsync();
            return View(opportunities);
        }
    }
}