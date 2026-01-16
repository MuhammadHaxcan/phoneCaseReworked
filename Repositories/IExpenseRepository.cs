using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface IExpenseRepository {
        Task<List<Expense>> GetAllExpensesAsync();
        Task<List<Expense>> GetExpensesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<Expense>> GetExpensesByCategoryAsync(int categoryId);
        Task<List<Expense>> GetExpensesByAccountAsync(int accountId);
        Task<Expense?> GetExpenseByIdAsync(int expenseId);
        Task AddExpenseAsync(Expense expense);
        Task UpdateExpenseAsync(Expense expense);
        Task DeleteExpenseAsync(int expenseId);
        Task<decimal> GetTotalExpensesByCategoryAsync(int categoryId, DateTime? startDate = null, DateTime? endDate = null);
        Task<Dictionary<int, decimal>> GetExpenseSummaryByCategoryAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}
