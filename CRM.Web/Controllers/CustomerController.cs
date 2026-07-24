using CRM.DTO.Company;
using CRM.DTO.Customer;
using CRM.DTO.User;
using CRM.Entities.Enums;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CRM.Web.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApiClient<CustomerReadDto, CustomerCreateDto, CustomerUpdateDto> _customerClient;
        private readonly ApiClient<CompanyReadDto, CompanyCreateDto, CompanyUpdateDto> _companyClient;
        private readonly ApiClient<UserReadDto, UserCreateDto, UserUpdateDto> _userClient;

        public CustomerController(
            ApiClient<CustomerReadDto, CustomerCreateDto, CustomerUpdateDto> customerClient,
            ApiClient<CompanyReadDto, CompanyCreateDto, CompanyUpdateDto> companyClient,
            ApiClient<UserReadDto, UserCreateDto, UserUpdateDto> userClient)
        {
            _customerClient = customerClient;
            _companyClient = companyClient;
            _userClient = userClient;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _customerClient.GetAllAsync();
            await PopulateDropdownsAsync();
            return View(customers);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Formu kontrol et, eksik/hatali alan var.";
                return RedirectToAction(nameof(Index));
            }

            await _customerClient.CreateAsync(dto);
            TempData["Success"] = "Musteri olusturuldu.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, CustomerUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Formu kontrol et, eksik/hatali alan var.";
                return RedirectToAction(nameof(Index));
            }

            await _customerClient.UpdateAsync(id, dto);
            TempData["Success"] = "Musteri guncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _customerClient.DeleteAsync(id);
            TempData["Success"] = "Musteri silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync()
        {
            var companies = await _companyClient.GetAllAsync();
            var users = await _userClient.GetAllAsync();

            ViewBag.Companies = new SelectList(companies, "Id", "CompanyName");
            ViewBag.Users = new SelectList(users, "Id", "FirstName");
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(CustomerStatus)));
        }
    }
}