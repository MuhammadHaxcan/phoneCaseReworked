using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface IBankAccountRepository {
        Task<List<BankAccount>> GetAllAccountsAsync();
        Task<List<BankAccount>> GetActiveAccountsAsync();
        Task<BankAccount?> GetAccountByIdAsync(int accountId);
        Task AddAccountAsync(BankAccount account);
        Task UpdateAccountAsync(BankAccount account);
        Task UpdateBalanceAsync(int accountId, decimal amount);
        Task<decimal> GetAccountBalanceAsync(int accountId);
    }
}
