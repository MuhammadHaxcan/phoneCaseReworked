using Microsoft.AspNetCore.Mvc;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Controllers {
    public class CustomerAdvanceController : Controller {
        private readonly ICustomerAdvanceRepository _customerAdvanceRepository;
        private readonly IBankAccountRepository _accountRepository;

        public CustomerAdvanceController(
            ICustomerAdvanceRepository customerAdvanceRepository,
            IBankAccountRepository accountRepository) {
            _customerAdvanceRepository = customerAdvanceRepository;
            _accountRepository = accountRepository;
        }

        public async Task<IActionResult> Index() {
            var viewModel = new CustomerAdvanceViewModel {
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                CustomerAdvance = new CustomerAdvance { AdvanceDate = DateTime.Today }
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetAccountBalance(int accountId) {
            var balance = await _accountRepository.GetAccountBalanceAsync(accountId);
            return Json(new { success = true, balance = balance });
        }

        [HttpPost]
        public async Task<IActionResult> SaveCustomerAdvance(CustomerAdvanceViewModel viewModel) {
            ModelState.Remove("Accounts");
            ModelState.Remove("CustomerAdvance.BankAccount");

            if (!ModelState.IsValid) {
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View("Index", viewModel);
            }

            // Add to account (incoming money)
            await _accountRepository.UpdateBalanceAsync(viewModel.CustomerAdvance.BankAccountId, viewModel.CustomerAdvance.Amount);
            // Save customer advance
            viewModel.CustomerAdvance.CreatedAt = DateTime.Now;
            await _customerAdvanceRepository.AddAsync(viewModel.CustomerAdvance);

            TempData["SuccessMessage"] = "Customer advance recorded successfully.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> History(int? accountId, DateTime? startDate, DateTime? endDate) {
            var customerAdvances = await _customerAdvanceRepository.GetAllAsync();

            if (accountId.HasValue && accountId > 0) {
                customerAdvances = customerAdvances.Where(a => a.BankAccountId == accountId.Value).ToList();
            }
            if (startDate.HasValue) {
                customerAdvances = customerAdvances.Where(a => a.AdvanceDate >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                customerAdvances = customerAdvances.Where(a => a.AdvanceDate <= endDate.Value).ToList();
            }

            var viewModel = new CustomerAdvanceHistoryViewModel {
                CustomerAdvances = customerAdvances,
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                SelectedAccountId = accountId,
                StartDate = startDate,
                EndDate = endDate,
                TotalAmount = customerAdvances.Sum(a => a.Amount)
            };
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int id) {
            var customerAdvance = await _customerAdvanceRepository.GetByIdAsync(id);
            if (customerAdvance == null) {
                return NotFound();
            }

            var viewModel = new CustomerAdvanceViewModel {
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                CustomerAdvance = customerAdvance
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CustomerAdvanceViewModel viewModel) {
            ModelState.Remove("Accounts");
            ModelState.Remove("CustomerAdvance.BankAccount");

            if (!ModelState.IsValid) {
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            var existingAdvance = await _customerAdvanceRepository.GetByIdAsync(viewModel.CustomerAdvance.CustomerAdvanceId);
            if (existingAdvance == null) {
                return NotFound();
            }

            // Reverse previous addition (subtract old amount)
            await _accountRepository.UpdateBalanceAsync(existingAdvance.BankAccountId, -existingAdvance.Amount);
            // Apply new addition
            await _accountRepository.UpdateBalanceAsync(viewModel.CustomerAdvance.BankAccountId, viewModel.CustomerAdvance.Amount);

            // Update the existing record
            existingAdvance.BankAccountId = viewModel.CustomerAdvance.BankAccountId;
            existingAdvance.Amount = viewModel.CustomerAdvance.Amount;
            existingAdvance.AdvanceDate = viewModel.CustomerAdvance.AdvanceDate;
            existingAdvance.CustomerName = viewModel.CustomerAdvance.CustomerName;
            existingAdvance.Description = viewModel.CustomerAdvance.Description;
            existingAdvance.Reference = viewModel.CustomerAdvance.Reference;
            await _customerAdvanceRepository.UpdateAsync(existingAdvance);

            TempData["SuccessMessage"] = "Customer advance updated successfully.";
            return RedirectToAction("History");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int customerAdvanceId) {
            var customerAdvance = await _customerAdvanceRepository.GetByIdAsync(customerAdvanceId);
            if (customerAdvance == null) {
                TempData["ErrorMessage"] = "Customer advance not found.";
                return RedirectToAction("History");
            }

            // Reverse the addition (subtract amount)
            await _accountRepository.UpdateBalanceAsync(customerAdvance.BankAccountId, -customerAdvance.Amount);
            await _customerAdvanceRepository.DeleteAsync(customerAdvance);

            TempData["SuccessMessage"] = "Customer advance deleted successfully.";
            return RedirectToAction("History");
        }
    }
}
