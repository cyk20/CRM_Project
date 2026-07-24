using CRM.DTO.Quote;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Web.Controllers
{
    public class QuoteController : Controller
    {
        private readonly ApiClient<QuoteReadDto, QuoteCreateDto, QuoteUpdateDto> _quoteClient;

        public QuoteController(ApiClient<QuoteReadDto, QuoteCreateDto, QuoteUpdateDto> quoteClient)
        {
            _quoteClient = quoteClient;
        }

        public async Task<IActionResult> Index()
        {
            var quotes = await _quoteClient.GetAllAsync();
            return View(quotes);
        }
    }
}