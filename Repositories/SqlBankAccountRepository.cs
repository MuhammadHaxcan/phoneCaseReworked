using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public class SqlBankAccountRepository : IBankAccountRepository {
        private readonly PhoneCaseDbContext _context;

        public SqlBankAccountRepository(PhoneCaseDbContext context) {
            _context = context;
        }

        public async Task<List<BankAccount>> GetAllAccountsAsync() {
            return await _context.BankAccounts
                .OrderBy(a => a.AccountType)
                .ThenBy(a => a.AccountName)
                .ToListAsync();
        }

        public async Task<List<BankAccount>> GetActiveAccountsAsync() {
            return await _context.BankAccounts
                .Where(a => a.IsActive)
                .OrderBy(a => a.AccountType)
                .ThenBy(a => a.AccountName)
                .ToListAsync();
        }

        public async Task<BankAccount?> GetAccountByIdAsync(int accountId) {
            return await _context.BankAccounts.FindAsync(accountId);
        }

        public async Task AddAccountAsync(BankAccount account) {
            await _context.BankAccounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAccountAsync(BankAccount account) {
            _context.BankAccounts.Update(account);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBalanceAsync(int accountId, decimal amount) {
            var account = await _context.BankAccounts.FindAsync(accountId);
            if (account != null) {
                account.CurrentBalance += amount;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<decimal> GetAccountBalanceAsync(int accountId) {
            var account = await _context.BankAccounts.FindAsync(accountId);
            return account?.CurrentBalance ?? 0;
        }
    }
}
