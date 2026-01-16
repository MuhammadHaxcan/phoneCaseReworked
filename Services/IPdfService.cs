using phoneCaseReworked.Controllers;
using phoneCaseReworked.Models;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Services
{
    public interface IPdfService
    {
        byte[] GenerateAccountLedgerPdf(AccountLedgerViewModel model);
        byte[] GenerateVendorLedgerPdf(List<LedgerTransactionViewModel> transactions, Vendor vendor, DateTime? startDate, DateTime? endDate);
        byte[] GenerateBusinessStatsPdf(StatsViewModel model);
        byte[] GenerateExpenseHistoryPdf(ExpenseHistoryViewModel model);
        byte[] GenerateCourierHistoryPdf(CourierReconciliationHistoryViewModel model);
        byte[] GeneratePaymentHistoryPdf(PaymentHistoryViewModel model);
        byte[] GeneratePurchaseHistoryPdf(VendorPurchaseHistoryViewModel model);
        byte[] GenerateVendorStatementPdf(VendorStatementViewModel model);
    }
}
