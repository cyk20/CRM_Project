using CRM.DTO.Sale;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Web.Controllers
{
    public class SaleController : Controller
    {
        private readonly ApiClient<SaleReadDto, SaleCreateDto, SaleUpdateDto> _saleClient;

        public SaleController(ApiClient<SaleReadDto, SaleCreateDto, SaleUpdateDto> saleClient)
        {
            _saleClient = saleClient;
        }

        public async Task<IActionResult> Index()
        {
            var sales = await _saleClient.GetAllAsync();
            return View(sales);
        }
    }
}