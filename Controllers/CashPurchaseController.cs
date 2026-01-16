using Microsoft.AspNetCore.Mvc;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Controllers {
    public class CashPurchaseController : Controller {
        private readonly ICashPurchaseRepository _cashPurchaseRepository;
        private readonly IBankAccountRepository _accountRepository;

        public CashPurchaseController(
            ICashPurchaseRepository cashPurchaseRepository,
            IBankAccountRepository accountRepository) {
            _cashPurchaseRepository = cashPurchaseRepository;
            _accountRepository = accountRepository;
        }

        public async Task<IActionResult> Index() {
            var viewModel = new CashPurchaseViewModel {
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                CashPurchase = new CashPurchase { PurchaseDate = DateTime.Today }
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetAccountBalance(int accountId) {
            var balance = await _accountRepository.GetAccountBalanceAsync(accountId);
            return Json(new { success = true, balance = balance });
        }

        [HttpPost]
        public async Task<IActionResult> SaveCashPurchase(CashPurchaseViewModel viewModel) {
            ModelState.Remove("Accounts");
            ModelState.Remove("CashPurchase.BankAccount");

            if (!ModelState.IsValid) {
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View("Index", viewModel);
            }

            var account = await _accountRepository.GetAccountByIdAsync(viewModel.CashPurchase.BankAccountId);
            if (account == null || viewModel.CashPurchase.Amount > account.CurrentBalance) {
                ModelState.AddModelError("CashPurchase.Amount", $"Insufficient balance. Available: Rs. {account?.CurrentBalance:N2}");
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View("Index", viewModel);
            }

            // Deduct from account
            await _accountRepository.UpdateBalanceAsync(viewModel.CashPurchase.BankAccountId, -viewModel.CashPurchase.Amount);
            // Save cash purchase
            viewModel.CashPurchase.CreatedAt = DateTime.Now;
            await _cashPurchaseRepository.AddAsync(viewModel.CashPurchase);

            TempData["SuccessMessage"] = "Cash purchase recorded successfully.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> History(int? accountId, DateTime? startDate, DateTime? endDate) {
            var cashPurchases = await _cashPurchaseRepository.GetAllAsync();

            if (accountId.HasValue && accountId > 0) {
                cashPurchases = cashPurchases.Where(c => c.BankAccountId == accountId.Value).ToList();
            }
            if (startDate.HasValue) {
                cashPurchases = cashPurchases.Where(c => c.PurchaseDate >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                cashPurchases = cashPurchases.Where(c => c.PurchaseDate <= endDate.Value).ToList();
            }

            var viewModel = new CashPurchaseHistoryViewModel {
                CashPurchases = cashPurchases,
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                SelectedAccountId = accountId,
                StartDate = startDate,
                EndDate = endDate,
                TotalAmount = cashPurchases.Sum(c => c.Amount)
            };
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int id) {
            var cashPurchase = await _cashPurchaseRepository.GetByIdAsync(id);
            if (cashPurchase == null) {
                return NotFound();
            }

            var viewModel = new CashPurchaseViewModel {
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                CashPurchase = cashPurchase
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CashPurchaseViewModel viewModel) {
            ModelState.Remove("Accounts");
            ModelState.Remove("CashPurchase.BankAccount");

            if (!ModelState.IsValid) {
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            var existingPurchase = await _cashPurchaseRepository.GetByIdAsync(viewModel.CashPurchase.CashPurchaseId);
            if (existingPurchase == null) {
                return NotFound();
            }

            // Reverse previous deduction
            await _accountRepository.UpdateBalanceAsync(existingPurchase.BankAccountId, existingPurchase.Amount);

            // Check new account balance
            var account = await _accountRepository.GetAccountByIdAsync(viewModel.CashPurchase.BankAccountId);
            if (account == null || viewModel.CashPurchase.Amount > account.CurrentBalance) {
                // Revert the reversal
                await _accountRepository.UpdateBalanceAsync(existingPurchase.BankAccountId, -existingPurchase.Amount);
                ModelState.AddModelError("CashPurchase.Amount", $"Insufficient balance. Available: Rs. {account?.CurrentBalance:N2}");
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            // Apply new deduction
            await _accountRepository.UpdateBalanceAsync(viewModel.CashPurchase.BankAccountId, -viewModel.CashPurchase.Amount);

            // Update the existing record
            existingPurchase.BankAccountId = viewModel.CashPurchase.BankAccountId;
            existingPurchase.Amount = viewModel.CashPurchase.Amount;
            existingPurchase.PurchaseDate = viewModel.CashPurchase.PurchaseDate;
            existingPurchase.Description = viewModel.CashPurchase.Description;
            existingPurchase.Reference = viewModel.CashPurchase.Reference;
            await _cashPurchaseRepository.UpdateAsync(existingPurchase);

            TempData["SuccessMessage"] = "Cash purchase updated successfully.";
            return RedirectToAction("History");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int cashPurchaseId) {
            var cashPurchase = await _cashPurchaseRepository.GetByIdAsync(cashPurchaseId);
            if (cashPurchase == null) {
                TempData["ErrorMessage"] = "Cash purchase not found.";
                return RedirectToAction("History");
            }

            // Reverse the deduction
            await _accountRepository.UpdateBalanceAsync(cashPurchase.BankAccountId, cashPurchase.Amount);
            await _cashPurchaseRepository.DeleteAsync(cashPurchase);

            TempData["SuccessMessage"] = "Cash purchase deleted successfully.";
            return RedirectToAction("History");
        }
    }
}
