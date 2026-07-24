using CRM.DTO.Customer;
using CRM.DTO.SupportTicket;
using CRM.DTO.User;
using CRM.Entities.Enums;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CRM.Web.Controllers
{
    public class SupportTicketController : Controller
    {
        private readonly ApiClient<SupportTicketReadDto, SupportTicketCreateDto, SupportTicketUpdateDto> _ticketClient;
        private readonly ApiClient<CustomerReadDto, CustomerCreateDto, CustomerUpdateDto> _customerClient;
        private readonly ApiClient<UserReadDto, UserCreateDto, UserUpdateDto> _userClient;

        public SupportTicketController(
            ApiClient<SupportTicketReadDto, SupportTicketCreateDto, SupportTicketUpdateDto> ticketClient,
            ApiClient<CustomerReadDto, CustomerCreateDto, CustomerUpdateDto> customerClient,
            ApiClient<UserReadDto, UserCreateDto, UserUpdateDto> userClient)
        {
            _ticketClient = ticketClient;
            _customerClient = customerClient;
            _userClient = userClient;
        }

        public async Task<IActionResult> Index()
        {
            var tickets = await _ticketClient.GetAllAsync();
            await PopulateDropdownsAsync();
            return View(tickets);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupportTicketCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Formu kontrol et, eksik/hatali alan var.";
                return RedirectToAction(nameof(Index));
            }

            await _ticketClient.CreateAsync(dto);
            TempData["Success"] = "Destek talebi olusturuldu.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync()
        {
            var customers = await _customerClient.GetAllAsync();
            var users = await _userClient.GetAllAsync();

            ViewBag.Customers = new SelectList(customers.Select(c => new { c.Id, FullName = c.FirstName + " " + c.LastName }), "Id", "FullName");
            ViewBag.Users = new SelectList(users, "Id", "FirstName");
            ViewBag.Priorities = new SelectList(Enum.GetValues(typeof(TicketPriority)));
            ViewBag.Statuses = new SelectList(Enum.GetValues(typeof(TicketStatus)));
        }
    }
}