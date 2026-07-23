using CRM.Business.Interfaces;
using CRM.DTO.SupportTicket;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupportTicketController : ControllerBase
    {
        private readonly ISupportTicketService _supportTicketService;

        public SupportTicketController(ISupportTicketService supportTicketService)
        {
            _supportTicketService = supportTicketService;
        }

        [HttpGet]
        public async Task<ActionResult<List<SupportTicketReadDto>>> GetAll()
        {
            var supportTickets = await _supportTicketService.GetAllAsync();
            return Ok(supportTickets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SupportTicketReadDto>> GetById(int id)
        {
            var supportTicket = await _supportTicketService.GetByIdAsync(id);

            if (supportTicket == null)
            {
                return NotFound();
            }

            return Ok(supportTicket);
        }

        [HttpPost]
        public async Task<ActionResult<SupportTicketReadDto>> Create(SupportTicketCreateDto dto)
        {
            var created = await _supportTicketService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SupportTicketUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("URL'deki id ile gövdedeki id uyuşmuyor.");
            }

            try
            {
                await _supportTicketService.UpdateAsync(dto);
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
                await _supportTicketService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}