using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public class SqlCourierRepository : ICourierRepository {
        private readonly PhoneCaseDbContext _context;

        public SqlCourierRepository(PhoneCaseDbContext context) {
            _context = context;
        }

        // CourierCompany methods
        public async Task<List<CourierCompany>> GetAllCouriersAsync() {
            return await _context.CourierCompanies
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<List<CourierCompany>> GetActiveCouriersAsync() {
            return await _context.CourierCompanies
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<CourierCompany?> GetCourierByIdAsync(int courierId) {
            return await _context.CourierCompanies.FindAsync(courierId);
        }

        public async Task AddCourierAsync(CourierCompany courier) {
            await _context.CourierCompanies.AddAsync(courier);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCourierAsync(CourierCompany courier) {
            _context.CourierCompanies.Update(courier);
            await _context.SaveChangesAsync();
        }

        // CourierReconciliation methods
        public async Task<List<CourierReconciliation>> GetAllReconciliationsAsync() {
            return await _context.CourierReconciliations
                .Include(r => r.CourierCompany)
                .Include(r => r.BankAccount)
                .OrderByDescending(r => r.ReconciliationDate)
                .ToListAsync();
        }

        public async Task<List<CourierReconciliation>> GetReconciliationsByCourierAsync(int courierId) {
            return await _context.CourierReconciliations
                .Include(r => r.CourierCompany)
                .Include(r => r.BankAccount)
                .Where(r => r.CourierCompanyId == courierId)
                .OrderByDescending(r => r.ReconciliationDate)
                .ToListAsync();
        }

        public async Task<List<CourierReconciliation>> GetReconciliationsByDateRangeAsync(DateTime startDate, DateTime endDate) {
            return await _context.CourierReconciliations
                .Include(r => r.CourierCompany)
                .Include(r => r.BankAccount)
                .Where(r => r.ReconciliationDate >= startDate && r.ReconciliationDate <= endDate)
                .OrderByDescending(r => r.ReconciliationDate)
                .ToListAsync();
        }

        public async Task<CourierReconciliation?> GetReconciliationByIdAsync(int reconciliationId) {
            return await _context.CourierReconciliations
                .Include(r => r.CourierCompany)
                .Include(r => r.BankAccount)
                .FirstOrDefaultAsync(r => r.ReconciliationId == reconciliationId);
        }

        public async Task AddReconciliationAsync(CourierReconciliation reconciliation) {
            await _context.CourierReconciliations.AddAsync(reconciliation);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateReconciliationAsync(CourierReconciliation reconciliation) {
            _context.CourierReconciliations.Update(reconciliation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteReconciliationAsync(int reconciliationId) {
            var reconciliation = await _context.CourierReconciliations.FindAsync(reconciliationId);
            if (reconciliation != null) {
                _context.CourierReconciliations.Remove(reconciliation);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<decimal> GetTotalReconciliationsByCourierAsync(int courierId, DateTime? startDate = null, DateTime? endDate = null) {
            var query = _context.CourierReconciliations.Where(r => r.CourierCompanyId == courierId);

            if (startDate.HasValue)
                query = query.Where(r => r.ReconciliationDate >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(r => r.ReconciliationDate <= endDate.Value);

            return await query.SumAsync(r => r.NetAmount);
        }
    }
}
