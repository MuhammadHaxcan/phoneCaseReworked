using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public class SqlExpenseCategoryRepository : IExpenseCategoryRepository {
        private readonly PhoneCaseDbContext _context;

        public SqlExpenseCategoryRepository(PhoneCaseDbContext context) {
            _context = context;
        }

        public async Task<List<ExpenseCategory>> GetAllCategoriesAsync() {
            return await _context.ExpenseCategories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<ExpenseCategory?> GetCategoryByIdAsync(int categoryId) {
            return await _context.ExpenseCategories.FindAsync(categoryId);
        }

        public async Task AddCategoryAsync(ExpenseCategory category) {
            await _context.ExpenseCategories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCategoryAsync(ExpenseCategory category) {
            _context.ExpenseCategories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int categoryId) {
            var category = await _context.ExpenseCategories.FindAsync(categoryId);
            if (category != null) {
                _context.ExpenseCategories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> CategoryExistsAsync(string name) {
            return await _context.ExpenseCategories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());
        }
    }
}
