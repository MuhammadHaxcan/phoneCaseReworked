using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface ICashPurchaseRepository {
        Task<List<CashPurchase>> GetAllAsync();
        Task<List<CashPurchase>> GetByAccountAsync(int accountId);
        Task<List<CashPurchase>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<CashPurchase?> GetByIdAsync(int id);
        Task AddAsync(CashPurchase cashPurchase);
        Task UpdateAsync(CashPurchase cashPurchase);
        Task DeleteAsync(CashPurchase cashPurchase);
    }
}
