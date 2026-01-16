using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class VendorStatementViewModel
    {
        public List<Vendor> Vendors { get; set; } = new();
        public int? SelectedVendorId { get; set; }
        public Vendor? SelectedVendor { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<LedgerTransactionViewModel> Transactions { get; set; } = new();
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal ClosingBalance { get; set; }
    }
}
