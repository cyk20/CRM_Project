using CRM.Business.Interfaces;
using CRM.DTO.QuoteItem;
using Microsoft.AspNetCore.Mvc;

namespace CRM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuoteItemController : ControllerBase
    {
        private readonly IQuoteItemService _quoteItemService;

        public QuoteItemController(IQuoteItemService quoteItemService)
        {
            _quoteItemService = quoteItemService;
        }

        [HttpGet]
        public async Task<ActionResult<List<QuoteItemReadDto>>> GetAll()
        {
            var quoteItems = await _quoteItemService.GetAllAsync();
            return Ok(quoteItems);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuoteItemReadDto>> GetById(int id)
        {
            var quoteItem = await _quoteItemService.GetByIdAsync(id);

            if (quoteItem == null)
            {
                return NotFound();
            }

            return Ok(quoteItem);
        }

        [HttpPost]
        public async Task<ActionResult<QuoteItemReadDto>> Create(QuoteItemCreateDto dto)
        {
            var created = await _quoteItemService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, QuoteItemUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("URL'deki id ile gövdedeki id uyuşmuyor.");
            }

            try
            {
                await _quoteItemService.UpdateAsync(dto);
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
                await _quoteItemService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}