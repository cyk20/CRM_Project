using CRM.DTO.Customer;

namespace CRM.Web.Models
{
    public class DashboardViewModel
    {
        public int CustomerCount { get; set; }
        public int OpenOpportunityCount { get; set; }
        public int PendingQuoteCount { get; set; }
        public decimal ThisMonthSalesTotal { get; set; }
        public List<CustomerReadDto> RecentCustomers { get; set; } = new();
    }
}