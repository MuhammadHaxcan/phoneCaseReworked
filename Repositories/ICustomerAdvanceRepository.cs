using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface ICustomerAdvanceRepository {
        Task<List<CustomerAdvance>> GetAllAsync();
        Task<List<CustomerAdvance>> GetByAccountAsync(int accountId);
        Task<CustomerAdvance?> GetByIdAsync(int id);
        Task AddAsync(CustomerAdvance advance);
        Task UpdateAsync(CustomerAdvance advance);
        Task DeleteAsync(CustomerAdvance advance);
    }
}
