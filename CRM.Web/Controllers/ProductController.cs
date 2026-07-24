using CRM.DTO.Product;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApiClient<ProductReadDto, ProductCreateDto, ProductUpdateDto> _productClient;

        public ProductController(ApiClient<ProductReadDto, ProductCreateDto, ProductUpdateDto> productClient)
        {
            _productClient = productClient;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productClient.GetAllAsync();
            return View(products);
        }
    }
}