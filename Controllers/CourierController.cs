using Microsoft.AspNetCore.Mvc;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.Services;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Controllers {
    public class CourierController : Controller {
        private readonly ICourierRepository _courierRepository;
        private readonly IBankAccountRepository _accountRepository;
        private readonly IPdfService _pdfService;

        public CourierController(
            ICourierRepository courierRepository,
            IBankAccountRepository accountRepository,
            IPdfService pdfService) {
            _courierRepository = courierRepository;
            _accountRepository = accountRepository;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index() {
            var viewModel = new CourierViewModel {
                Couriers = await _courierRepository.GetAllCouriersAsync(),
                Courier = new CourierCompany { IsActive = true }
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCourier(CourierViewModel viewModel) {
            ModelState.Remove("Couriers");

            if (!ModelState.IsValid) {
                viewModel.Couriers = await _courierRepository.GetAllCouriersAsync();
                return View("Index", viewModel);
            }

            if (viewModel.Courier.CourierCompanyId == 0) {
                await _courierRepository.AddCourierAsync(viewModel.Courier);
                TempData["SuccessMessage"] = "Courier company added successfully.";
            } else {
                await _courierRepository.UpdateCourierAsync(viewModel.Courier);
                TempData["SuccessMessage"] = "Courier company updated successfully.";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id) {
            var courier = await _courierRepository.GetCourierByIdAsync(id);
            if (courier == null) {
                return NotFound();
            }

            var viewModel = new CourierViewModel {
                Couriers = await _courierRepository.GetAllCouriersAsync(),
                Courier = courier
            };
            return View("Index", viewModel);
        }

        public async Task<IActionResult> Reconcile() {
            var viewModel = new CourierReconciliationViewModel {
                Couriers = await _courierRepository.GetActiveCouriersAsync(),
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                Reconciliation = new CourierReconciliation { ReconciliationDate = DateTime.Today }
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetAccountBalance(int accountId) {
            var balance = await _accountRepository.GetAccountBalanceAsync(accountId);
            return Json(new { success = true, balance = balance });
        }

        [HttpPost]
        public async Task<IActionResult> Reconcile(CourierReconciliationViewModel viewModel) {
            ModelState.Remove("Couriers");
            ModelState.Remove("Accounts");
            ModelState.Remove("Reconciliation.CourierCompany");
            ModelState.Remove("Reconciliation.BankAccount");

            if (!ModelState.IsValid) {
                viewModel.Couriers = await _courierRepository.GetActiveCouriersAsync();
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            if (viewModel.Reconciliation.CourierCharges > viewModel.Reconciliation.TotalCODAmount) {
                ModelState.AddModelError("Reconciliation.CourierCharges", "Courier charges cannot exceed total COD amount.");
                viewModel.Couriers = await _courierRepository.GetActiveCouriersAsync();
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            // Calculate net amount
            viewModel.Reconciliation.NetAmount = viewModel.Reconciliation.TotalCODAmount - viewModel.Reconciliation.CourierCharges;

            // Add to account balance
            await _accountRepository.UpdateBalanceAsync(viewModel.Reconciliation.BankAccountId, viewModel.Reconciliation.NetAmount);
            // Save reconciliation
            viewModel.Reconciliation.CreatedAt = DateTime.Now;
            await _courierRepository.AddReconciliationAsync(viewModel.Reconciliation);

            TempData["SuccessMessage"] = $"COD payment of Rs. {viewModel.Reconciliation.NetAmount:N2} recorded successfully.";
            return RedirectToAction("Reconcile");
        }

        public async Task<IActionResult> History(int? courierId, DateTime? startDate, DateTime? endDate) {
            var reconciliations = await _courierRepository.GetAllReconciliationsAsync();

            if (courierId.HasValue && courierId > 0) {
                reconciliations = reconciliations.Where(r => r.CourierCompanyId == courierId.Value).ToList();
            }
            if (startDate.HasValue) {
                reconciliations = reconciliations.Where(r => r.ReconciliationDate >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                reconciliations = reconciliations.Where(r => r.ReconciliationDate <= endDate.Value).ToList();
            }

            var viewModel = new CourierReconciliationHistoryViewModel {
                Reconciliations = reconciliations,
                Couriers = await _courierRepository.GetAllCouriersAsync(),
                SelectedCourierId = courierId,
                StartDate = startDate,
                EndDate = endDate,
                TotalCODAmount = reconciliations.Sum(r => r.TotalCODAmount),
                TotalCharges = reconciliations.Sum(r => r.CourierCharges),
                TotalNetAmount = reconciliations.Sum(r => r.NetAmount)
            };
            return View(viewModel);
        }

        public async Task<IActionResult> EditReconciliation(int id) {
            var reconciliation = await _courierRepository.GetReconciliationByIdAsync(id);
            if (reconciliation == null) {
                return NotFound();
            }

            var viewModel = new CourierReconciliationViewModel {
                Couriers = await _courierRepository.GetActiveCouriersAsync(),
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                Reconciliation = reconciliation
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> EditReconciliation(CourierReconciliationViewModel viewModel) {
            ModelState.Remove("Couriers");
            ModelState.Remove("Accounts");
            ModelState.Remove("Reconciliation.CourierCompany");
            ModelState.Remove("Reconciliation.BankAccount");

            if (!ModelState.IsValid) {
                viewModel.Couriers = await _courierRepository.GetActiveCouriersAsync();
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            var existingRec = await _courierRepository.GetReconciliationByIdAsync(viewModel.Reconciliation.ReconciliationId);
            if (existingRec == null) {
                return NotFound();
            }

            // Reverse previous addition
            await _accountRepository.UpdateBalanceAsync(existingRec.BankAccountId, -existingRec.NetAmount);

            // Calculate new net amount
            viewModel.Reconciliation.NetAmount = viewModel.Reconciliation.TotalCODAmount - viewModel.Reconciliation.CourierCharges;

            // Add new amount
            await _accountRepository.UpdateBalanceAsync(viewModel.Reconciliation.BankAccountId, viewModel.Reconciliation.NetAmount);
            await _courierRepository.UpdateReconciliationAsync(viewModel.Reconciliation);

            TempData["SuccessMessage"] = "Reconciliation updated successfully.";
            return RedirectToAction("History");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReconciliation(int reconciliationId) {
            var reconciliation = await _courierRepository.GetReconciliationByIdAsync(reconciliationId);
            if (reconciliation == null) {
                TempData["ErrorMessage"] = "Reconciliation not found.";
                return RedirectToAction("History");
            }

            // Reverse the addition
            await _accountRepository.UpdateBalanceAsync(reconciliation.BankAccountId, -reconciliation.NetAmount);
            await _courierRepository.DeleteReconciliationAsync(reconciliationId);

            TempData["SuccessMessage"] = "Reconciliation deleted successfully.";
            return RedirectToAction("History");
        }

        public async Task<IActionResult> HistoryPdf(int? courierId, DateTime? startDate, DateTime? endDate) {
            var reconciliations = await _courierRepository.GetAllReconciliationsAsync();

            if (courierId.HasValue && courierId > 0) {
                reconciliations = reconciliations.Where(r => r.CourierCompanyId == courierId.Value).ToList();
            }
            if (startDate.HasValue) {
                reconciliations = reconciliations.Where(r => r.ReconciliationDate >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                reconciliations = reconciliations.Where(r => r.ReconciliationDate <= endDate.Value).ToList();
            }

            var viewModel = new CourierReconciliationHistoryViewModel {
                Reconciliations = reconciliations,
                Couriers = await _courierRepository.GetAllCouriersAsync(),
                SelectedCourierId = courierId,
                StartDate = startDate,
                EndDate = endDate,
                TotalCODAmount = reconciliations.Sum(r => r.TotalCODAmount),
                TotalCharges = reconciliations.Sum(r => r.CourierCharges),
                TotalNetAmount = reconciliations.Sum(r => r.NetAmount)
            };

            var fileName = $"CODHistory_{DateTime.Now:yyyyMMdd}.pdf";
            var pdfBytes = _pdfService.GenerateCourierHistoryPdf(viewModel);
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
