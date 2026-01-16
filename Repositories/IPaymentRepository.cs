using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface IPaymentRepository {
        Task<bool> HasPaymentsAfterDateAsync(int vendorId, DateTime purchaseDate);
        Task AddPaymentAsync(Payment payment);
        Task<List<Payment>> GetPaymentHistoryByVendorAsync(int vendorId);
        Task<decimal> GetTotalPaymentsByVendorAsync(int vendorId, DateTime date);
        Task<List<Payment>> GetPaymentsByBankAccountAsync(int bankAccountId);
        Task<Payment?> GetPaymentByIdAsync(int paymentId);
        Task UpdatePaymentAsync(Payment payment);
        Task DeletePaymentAsync(Payment payment);
        Task<List<Payment>> GetAllPaymentsAsync();
    }
}
