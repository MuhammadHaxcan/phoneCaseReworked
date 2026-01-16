using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public class SqlCashPurchaseRepository : ICashPurchaseRepository {
        private readonly PhoneCaseDbContext _context;

        public SqlCashPurchaseRepository(PhoneCaseDbContext context) {
            _context = context;
        }

        public async Task<List<CashPurchase>> GetAllAsync() {
            return await _context.CashPurchases
                .Include(c => c.BankAccount)
                .OrderByDescending(c => c.PurchaseDate)
                .ThenByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<CashPurchase>> GetByAccountAsync(int accountId) {
            return await _context.CashPurchases
                .Include(c => c.BankAccount)
                .Where(c => c.BankAccountId == accountId)
                .OrderByDescending(c => c.PurchaseDate)
                .ThenByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<CashPurchase>> GetByDateRangeAsync(DateTime startDate, DateTime endDate) {
            return await _context.CashPurchases
                .Include(c => c.BankAccount)
                .Where(c => c.PurchaseDate >= startDate && c.PurchaseDate <= endDate)
                .OrderByDescending(c => c.PurchaseDate)
                .ThenByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<CashPurchase?> GetByIdAsync(int id) {
            return await _context.CashPurchases
                .Include(c => c.BankAccount)
                .FirstOrDefaultAsync(c => c.CashPurchaseId == id);
        }

        public async Task AddAsync(CashPurchase cashPurchase) {
            await _context.CashPurchases.AddAsync(cashPurchase);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CashPurchase cashPurchase) {
            _context.CashPurchases.Update(cashPurchase);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(CashPurchase cashPurchase) {
            _context.CashPurchases.Remove(cashPurchase);
            await _context.SaveChangesAsync();
        }
    }
}
