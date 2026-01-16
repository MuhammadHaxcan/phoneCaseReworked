using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public class SqlCustomerAdvanceRepository : ICustomerAdvanceRepository {
        private readonly PhoneCaseDbContext _context;

        public SqlCustomerAdvanceRepository(PhoneCaseDbContext context) {
            _context = context;
        }

        public async Task<List<CustomerAdvance>> GetAllAsync() {
            return await _context.CustomerAdvances
                .Include(a => a.BankAccount)
                .OrderByDescending(a => a.AdvanceDate)
                .ThenByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<CustomerAdvance>> GetByAccountAsync(int accountId) {
            return await _context.CustomerAdvances
                .Include(a => a.BankAccount)
                .Where(a => a.BankAccountId == accountId)
                .OrderByDescending(a => a.AdvanceDate)
                .ThenByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<CustomerAdvance?> GetByIdAsync(int id) {
            return await _context.CustomerAdvances
                .Include(a => a.BankAccount)
                .FirstOrDefaultAsync(a => a.CustomerAdvanceId == id);
        }

        public async Task AddAsync(CustomerAdvance advance) {
            _context.CustomerAdvances.Add(advance);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CustomerAdvance advance) {
            _context.CustomerAdvances.Update(advance);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(CustomerAdvance advance) {
            _context.CustomerAdvances.Remove(advance);
            await _context.SaveChangesAsync();
        }
    }
}
