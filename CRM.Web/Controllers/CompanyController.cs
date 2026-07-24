using CRM.DTO.Company;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Web.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ApiClient<CompanyReadDto, CompanyCreateDto, CompanyUpdateDto> _companyClient;

        public CompanyController(ApiClient<CompanyReadDto, CompanyCreateDto, CompanyUpdateDto> companyClient)
        {
            _companyClient = companyClient;
        }

        public async Task<IActionResult> Index()
        {
            var companies = await _companyClient.GetAllAsync();
            return View(companies);
        }
    }
}