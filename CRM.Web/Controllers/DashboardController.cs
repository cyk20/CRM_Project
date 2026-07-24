using CRM.DTO.Customer;
using CRM.DTO.Opportunity;
using CRM.DTO.Quote;
using CRM.DTO.Sale;
using CRM.Entities.Enums;
using CRM.Web.Models;
using CRM.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRM.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApiClient<CustomerReadDto, CustomerCreateDto, CustomerUpdateDto> _customerClient;
        private readonly ApiClient<OpportunityReadDto, OpportunityCreateDto, OpportunityUpdateDto> _opportunityClient;
        private readonly ApiClient<QuoteReadDto, QuoteCreateDto, QuoteUpdateDto> _quoteClient;
        private readonly ApiClient<SaleReadDto, SaleCreateDto, SaleUpdateDto> _saleClient;

        public DashboardController(
            ApiClient<CustomerReadDto, CustomerCreateDto, CustomerUpdateDto> customerClient,
            ApiClient<OpportunityReadDto, OpportunityCreateDto, OpportunityUpdateDto> opportunityClient,
            ApiClient<QuoteReadDto, QuoteCreateDto, QuoteUpdateDto> quoteClient,
            ApiClient<SaleReadDto, SaleCreateDto, SaleUpdateDto> saleClient)
        {
            _customerClient = customerClient;
            _opportunityClient = opportunityClient;
            _quoteClient = quoteClient;
            _saleClient = saleClient;
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _customerClient.GetAllAsync();
            var opportunities = await _opportunityClient.GetAllAsync();
            var quotes = await _quoteClient.GetAllAsync();
            var sales = await _saleClient.GetAllAsync();

            var now = DateTime.Now;

            var model = new DashboardViewModel
            {
                CustomerCount = customers.Count,
                OpenOpportunityCount = opportunities.Count(o => o.Status != OpportunityStatus.Won && o.Status != OpportunityStatus.Lost),
                PendingQuoteCount = quotes.Count(q => q.Status == QuoteStatus.Sent),
                ThisMonthSalesTotal = sales.Where(s => s.SaleDate.Month == now.Month && s.SaleDate.Year == now.Year).Sum(s => s.TotalAmount),
                RecentCustomers = customers.OrderByDescending(c => c.CreatedDate).Take(5).ToList()
            };

            return View(model);
        }
    }
}