using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class CourierViewModel
    {
        public List<CourierCompany> Couriers { get; set; } = new();
        public CourierCompany Courier { get; set; } = new();
    }

    public class CourierReconciliationViewModel
    {
        public List<CourierCompany> Couriers { get; set; } = new();
        public List<BankAccount> Accounts { get; set; } = new();
        public CourierReconciliation Reconciliation { get; set; } = new();
        public decimal? SelectedAccountBalance { get; set; }
    }

    public class CourierReconciliationHistoryViewModel
    {
        public List<CourierReconciliation> Reconciliations { get; set; } = new();
        public List<CourierCompany> Couriers { get; set; } = new();
        public int? SelectedCourierId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalNetAmount { get; set; }
        public decimal TotalCODAmount { get; set; }
        public decimal TotalCharges { get; set; }
    }
}
