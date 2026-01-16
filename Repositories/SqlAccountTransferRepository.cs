using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public class SqlAccountTransferRepository : IAccountTransferRepository {
        private readonly PhoneCaseDbContext _context;

        public SqlAccountTransferRepository(PhoneCaseDbContext context) {
            _context = context;
        }

        public async Task<List<AccountTransfer>> GetAllTransfersAsync() {
            return await _context.AccountTransfers
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .OrderByDescending(t => t.TransferDate)
                .ToListAsync();
        }

        public async Task<List<AccountTransfer>> GetTransfersByAccountAsync(int accountId) {
            return await _context.AccountTransfers
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Where(t => t.FromAccountId == accountId || t.ToAccountId == accountId)
                .OrderByDescending(t => t.TransferDate)
                .ToListAsync();
        }

        public async Task<List<AccountTransfer>> GetTransfersByDateRangeAsync(DateTime startDate, DateTime endDate) {
            return await _context.AccountTransfers
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Where(t => t.TransferDate >= startDate && t.TransferDate <= endDate)
                .OrderByDescending(t => t.TransferDate)
                .ToListAsync();
        }

        public async Task<AccountTransfer?> GetTransferByIdAsync(int transferId) {
            return await _context.AccountTransfers
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.TransferId == transferId);
        }

        public async Task AddTransferAsync(AccountTransfer transfer) {
            await _context.AccountTransfers.AddAsync(transfer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTransferAsync(int transferId) {
            var transfer = await _context.AccountTransfers.FindAsync(transferId);
            if (transfer != null) {
                _context.AccountTransfers.Remove(transfer);
                await _context.SaveChangesAsync();
            }
        }
    }
}
