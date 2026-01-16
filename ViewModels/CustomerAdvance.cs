using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class CustomerAdvanceViewModel
    {
        public List<BankAccount> Accounts { get; set; } = new();
        public CustomerAdvance CustomerAdvance { get; set; } = new();
        public decimal? SelectedAccountBalance { get; set; }
    }

    public class CustomerAdvanceHistoryViewModel
    {
        public List<CustomerAdvance> CustomerAdvances { get; set; } = new();
        public List<BankAccount> Accounts { get; set; } = new();
        public int? SelectedAccountId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
