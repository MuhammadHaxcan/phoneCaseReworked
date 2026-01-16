using phoneCaseReworked.Models;

namespace phoneCaseReworked.Repositories {
    public interface ICourierRepository {
        // CourierCompany methods
        Task<List<CourierCompany>> GetAllCouriersAsync();
        Task<List<CourierCompany>> GetActiveCouriersAsync();
        Task<CourierCompany?> GetCourierByIdAsync(int courierId);
        Task AddCourierAsync(CourierCompany courier);
        Task UpdateCourierAsync(CourierCompany courier);

        // CourierReconciliation methods
        Task<List<CourierReconciliation>> GetAllReconciliationsAsync();
        Task<List<CourierReconciliation>> GetReconciliationsByCourierAsync(int courierId);
        Task<List<CourierReconciliation>> GetReconciliationsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<CourierReconciliation?> GetReconciliationByIdAsync(int reconciliationId);
        Task AddReconciliationAsync(CourierReconciliation reconciliation);
        Task UpdateReconciliationAsync(CourierReconciliation reconciliation);
        Task DeleteReconciliationAsync(int reconciliationId);
        Task<decimal> GetTotalReconciliationsByCourierAsync(int courierId, DateTime? startDate = null, DateTime? endDate = null);
    }
}
