using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class CashPurchaseViewModel
    {
        public List<BankAccount> Accounts { get; set; } = new();
        public CashPurchase CashPurchase { get; set; } = new();
        public decimal? SelectedAccountBalance { get; set; }
    }

    public class CashPurchaseHistoryViewModel
    {
        public List<CashPurchase> CashPurchases { get; set; } = new();
        public List<BankAccount> Accounts { get; set; } = new();
        public int? SelectedAccountId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
