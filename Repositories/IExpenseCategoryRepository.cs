using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface IExpenseCategoryRepository {
        Task<List<ExpenseCategory>> GetAllCategoriesAsync();
        Task<ExpenseCategory?> GetCategoryByIdAsync(int categoryId);
        Task AddCategoryAsync(ExpenseCategory category);
        Task UpdateCategoryAsync(ExpenseCategory category);
        Task DeleteCategoryAsync(int categoryId);
        Task<bool> CategoryExistsAsync(string name);
    }
}
