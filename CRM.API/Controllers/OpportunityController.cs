using CRM.Business.Interfaces;
using CRM.DTO.Opportunity;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OpportunityController : ControllerBase
    {
        private readonly IOpportunityService _opportunityService;

        public OpportunityController(IOpportunityService opportunityService)
        {
            _opportunityService = opportunityService;
        }

        [HttpGet]
        public async Task<ActionResult<List<OpportunityReadDto>>> GetAll()
        {
            var opportunities = await _opportunityService.GetAllAsync();
            return Ok(opportunities);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OpportunityReadDto>> GetById(int id)
        {
            var opportunity = await _opportunityService.GetByIdAsync(id);

            if (opportunity == null)
            {
                return NotFound();
            }

            return Ok(opportunity);
        }

        [HttpPost]
        public async Task<ActionResult<OpportunityReadDto>> Create(OpportunityCreateDto dto)
        {
            var created = await _opportunityService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, OpportunityUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("URL'deki id ile gövdedeki id uyuşmuyor.");
            }

            try
            {
                await _opportunityService.UpdateAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _opportunityService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}