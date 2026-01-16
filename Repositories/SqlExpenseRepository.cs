using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public class SqlExpenseRepository : IExpenseRepository {
        private readonly PhoneCaseDbContext _context;

        public SqlExpenseRepository(PhoneCaseDbContext context) {
            _context = context;
        }

        public async Task<List<Expense>> GetAllExpensesAsync() {
            return await _context.Expenses
                .Include(e => e.BankAccount)
                .Include(e => e.ExpenseCategory)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();
        }

        public async Task<List<Expense>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate) {
            return await _context.Expenses
                .Include(e => e.BankAccount)
                .Include(e => e.ExpenseCategory)
                .Where(e => e.ExpenseDate >= startDate && e.ExpenseDate <= endDate)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();
        }

        public async Task<List<Expense>> GetExpensesByCategoryAsync(int categoryId) {
            return await _context.Expenses
                .Include(e => e.BankAccount)
                .Include(e => e.ExpenseCategory)
                .Where(e => e.CategoryId == categoryId)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();
        }

        public async Task<List<Expense>> GetExpensesByAccountAsync(int accountId) {
            return await _context.Expenses
                .Include(e => e.BankAccount)
                .Include(e => e.ExpenseCategory)
                .Where(e => e.BankAccountId == accountId)
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();
        }

        public async Task<Expense?> GetExpenseByIdAsync(int expenseId) {
            return await _context.Expenses
                .Include(e => e.BankAccount)
                .Include(e => e.ExpenseCategory)
                .FirstOrDefaultAsync(e => e.ExpenseId == expenseId);
        }

        public async Task AddExpenseAsync(Expense expense) {
            await _context.Expenses.AddAsync(expense);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateExpenseAsync(Expense expense) {
            _context.Expenses.Update(expense);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteExpenseAsync(int expenseId) {
            var expense = await _context.Expenses.FindAsync(expenseId);
            if (expense != null) {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<decimal> GetTotalExpensesByCategoryAsync(int categoryId, DateTime? startDate = null, DateTime? endDate = null) {
            var query = _context.Expenses.Where(e => e.CategoryId == categoryId);

            if (startDate.HasValue)
                query = query.Where(e => e.ExpenseDate >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(e => e.ExpenseDate <= endDate.Value);

            return await query.SumAsync(e => e.Amount);
        }

        public async Task<Dictionary<int, decimal>> GetExpenseSummaryByCategoryAsync(DateTime? startDate = null, DateTime? endDate = null) {
            var query = _context.Expenses.AsQueryable();

            if (startDate.HasValue)
                query = query.Where(e => e.ExpenseDate >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(e => e.ExpenseDate <= endDate.Value);

            return await query
                .GroupBy(e => e.CategoryId)
                .Select(g => new { CategoryId = g.Key, Total = g.Sum(e => e.Amount) })
                .ToDictionaryAsync(x => x.CategoryId, x => x.Total);
        }
    }
}
