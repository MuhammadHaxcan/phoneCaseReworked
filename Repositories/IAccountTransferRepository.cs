using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface IAccountTransferRepository {
        Task<List<AccountTransfer>> GetAllTransfersAsync();
        Task<List<AccountTransfer>> GetTransfersByAccountAsync(int accountId);
        Task<List<AccountTransfer>> GetTransfersByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<AccountTransfer?> GetTransferByIdAsync(int transferId);
        Task AddTransferAsync(AccountTransfer transfer);
        Task DeleteTransferAsync(int transferId);
    }
}
