using Microsoft.AspNetCore.Mvc;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.Services;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Controllers {
    public class ExpenseController : Controller {
        private readonly IExpenseRepository _expenseRepository;
        private readonly IExpenseCategoryRepository _categoryRepository;
        private readonly IBankAccountRepository _accountRepository;
        private readonly IPdfService _pdfService;

        public ExpenseController(
            IExpenseRepository expenseRepository,
            IExpenseCategoryRepository categoryRepository,
            IBankAccountRepository accountRepository,
            IPdfService pdfService) {
            _expenseRepository = expenseRepository;
            _categoryRepository = categoryRepository;
            _accountRepository = accountRepository;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index() {
            var viewModel = new ExpenseViewModel {
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                Categories = await _categoryRepository.GetAllCategoriesAsync(),
                Expense = new Expense { ExpenseDate = DateTime.Today }
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetAccountBalance(int accountId) {
            var balance = await _accountRepository.GetAccountBalanceAsync(accountId);
            return Json(new { success = true, balance = balance });
        }

        [HttpPost]
        public async Task<IActionResult> SaveExpense(ExpenseViewModel viewModel) {
            ModelState.Remove("Accounts");
            ModelState.Remove("Categories");
            ModelState.Remove("Expense.BankAccount");
            ModelState.Remove("Expense.ExpenseCategory");

            if (!ModelState.IsValid) {
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                viewModel.Categories = await _categoryRepository.GetAllCategoriesAsync();
                return View("Index", viewModel);
            }

            var account = await _accountRepository.GetAccountByIdAsync(viewModel.Expense.BankAccountId);
            if (account == null || viewModel.Expense.Amount > account.CurrentBalance) {
                ModelState.AddModelError("Expense.Amount", $"Insufficient balance. Available: Rs. {account?.CurrentBalance:N2}");
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                viewModel.Categories = await _categoryRepository.GetAllCategoriesAsync();
                return View("Index", viewModel);
            }

            // Deduct from account
            await _accountRepository.UpdateBalanceAsync(viewModel.Expense.BankAccountId, -viewModel.Expense.Amount);
            // Save expense
            viewModel.Expense.CreatedAt = DateTime.Now;
            await _expenseRepository.AddExpenseAsync(viewModel.Expense);

            TempData["SuccessMessage"] = "Expense recorded successfully.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> History(int? categoryId, int? accountId, DateTime? startDate, DateTime? endDate) {
            var expenses = await _expenseRepository.GetAllExpensesAsync();

            if (categoryId.HasValue && categoryId > 0) {
                expenses = expenses.Where(e => e.CategoryId == categoryId.Value).ToList();
            }
            if (accountId.HasValue && accountId > 0) {
                expenses = expenses.Where(e => e.BankAccountId == accountId.Value).ToList();
            }
            if (startDate.HasValue) {
                expenses = expenses.Where(e => e.ExpenseDate >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                expenses = expenses.Where(e => e.ExpenseDate <= endDate.Value).ToList();
            }

            var viewModel = new ExpenseHistoryViewModel {
                Expenses = expenses,
                Categories = await _categoryRepository.GetAllCategoriesAsync(),
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                SelectedCategoryId = categoryId,
                SelectedAccountId = accountId,
                StartDate = startDate,
                EndDate = endDate,
                TotalExpenses = expenses.Sum(e => e.Amount)
            };
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(int id) {
            var expense = await _expenseRepository.GetExpenseByIdAsync(id);
            if (expense == null) {
                return NotFound();
            }

            var viewModel = new ExpenseViewModel {
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                Categories = await _categoryRepository.GetAllCategoriesAsync(),
                Expense = expense
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ExpenseViewModel viewModel) {
            ModelState.Remove("Accounts");
            ModelState.Remove("Categories");
            ModelState.Remove("Expense.BankAccount");
            ModelState.Remove("Expense.ExpenseCategory");

            if (!ModelState.IsValid) {
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                viewModel.Categories = await _categoryRepository.GetAllCategoriesAsync();
                return View(viewModel);
            }

            var existingExpense = await _expenseRepository.GetExpenseByIdAsync(viewModel.Expense.ExpenseId);
            if (existingExpense == null) {
                return NotFound();
            }

            // Reverse previous deduction
            await _accountRepository.UpdateBalanceAsync(existingExpense.BankAccountId, existingExpense.Amount);

            // Check new account balance
            var account = await _accountRepository.GetAccountByIdAsync(viewModel.Expense.BankAccountId);
            if (account == null || viewModel.Expense.Amount > account.CurrentBalance) {
                // Revert the reversal
                await _accountRepository.UpdateBalanceAsync(existingExpense.BankAccountId, -existingExpense.Amount);
                ModelState.AddModelError("Expense.Amount", $"Insufficient balance. Available: Rs. {account?.CurrentBalance:N2}");
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                viewModel.Categories = await _categoryRepository.GetAllCategoriesAsync();
                return View(viewModel);
            }

            // Apply new deduction
            await _accountRepository.UpdateBalanceAsync(viewModel.Expense.BankAccountId, -viewModel.Expense.Amount);
            await _expenseRepository.UpdateExpenseAsync(viewModel.Expense);

            TempData["SuccessMessage"] = "Expense updated successfully.";
            return RedirectToAction("History");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int expenseId) {
            var expense = await _expenseRepository.GetExpenseByIdAsync(expenseId);
            if (expense == null) {
                TempData["ErrorMessage"] = "Expense not found.";
                return RedirectToAction("History");
            }

            // Reverse the deduction
            await _accountRepository.UpdateBalanceAsync(expense.BankAccountId, expense.Amount);
            await _expenseRepository.DeleteExpenseAsync(expenseId);

            TempData["SuccessMessage"] = "Expense deleted successfully.";
            return RedirectToAction("History");
        }

        public async Task<IActionResult> Categories() {
            var viewModel = new ExpenseCategoryViewModel {
                Categories = await _categoryRepository.GetAllCategoriesAsync(),
                Category = new ExpenseCategory()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCategory(ExpenseCategoryViewModel viewModel) {
            ModelState.Remove("Categories");

            if (!ModelState.IsValid) {
                viewModel.Categories = await _categoryRepository.GetAllCategoriesAsync();
                return View("Categories", viewModel);
            }

            if (viewModel.Category.CategoryId == 0) {
                if (await _categoryRepository.CategoryExistsAsync(viewModel.Category.Name)) {
                    ModelState.AddModelError("Category.Name", "Category already exists.");
                    viewModel.Categories = await _categoryRepository.GetAllCategoriesAsync();
                    return View("Categories", viewModel);
                }
                await _categoryRepository.AddCategoryAsync(viewModel.Category);
                TempData["SuccessMessage"] = "Category added successfully.";
            } else {
                await _categoryRepository.UpdateCategoryAsync(viewModel.Category);
                TempData["SuccessMessage"] = "Category updated successfully.";
            }

            return RedirectToAction("Categories");
        }

        public async Task<IActionResult> EditCategory(int id) {
            var category = await _categoryRepository.GetCategoryByIdAsync(id);
            if (category == null) {
                return NotFound();
            }

            var viewModel = new ExpenseCategoryViewModel {
                Categories = await _categoryRepository.GetAllCategoriesAsync(),
                Category = category
            };
            return View("Categories", viewModel);
        }

        public async Task<IActionResult> Analytics(DateTime? startDate, DateTime? endDate) {
            var now = DateTime.Today;
            var thisMonthStart = new DateTime(now.Year, now.Month, 1);
            var lastMonthStart = thisMonthStart.AddMonths(-1);
            var lastMonthEnd = thisMonthStart.AddDays(-1);

            var allExpenses = await _expenseRepository.GetAllExpensesAsync();
            var categories = await _categoryRepository.GetAllCategoriesAsync();

            var filteredExpenses = allExpenses;
            if (startDate.HasValue) {
                filteredExpenses = filteredExpenses.Where(e => e.ExpenseDate >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                filteredExpenses = filteredExpenses.Where(e => e.ExpenseDate <= endDate.Value).ToList();
            }

            var thisMonthExpenses = allExpenses.Where(e => e.ExpenseDate >= thisMonthStart).ToList();
            var lastMonthExpenses = allExpenses.Where(e => e.ExpenseDate >= lastMonthStart && e.ExpenseDate <= lastMonthEnd).ToList();

            var categoryBreakdowns = new List<CategoryBreakdown>();
            decimal total = filteredExpenses.Sum(e => e.Amount);

            foreach (var category in categories) {
                var thisMonth = thisMonthExpenses.Where(e => e.CategoryId == category.CategoryId).Sum(e => e.Amount);
                var lastMonth = lastMonthExpenses.Where(e => e.CategoryId == category.CategoryId).Sum(e => e.Amount);
                var categoryTotal = filteredExpenses.Where(e => e.CategoryId == category.CategoryId).Sum(e => e.Amount);

                if (categoryTotal > 0 || thisMonth > 0 || lastMonth > 0) {
                    categoryBreakdowns.Add(new CategoryBreakdown {
                        CategoryId = category.CategoryId,
                        CategoryName = category.Name,
                        ThisMonth = thisMonth,
                        LastMonth = lastMonth,
                        Total = categoryTotal,
                        Percentage = total > 0 ? (categoryTotal / total) * 100 : 0
                    });
                }
            }

            var topCategory = categoryBreakdowns.OrderByDescending(c => c.Total).FirstOrDefault();

            var viewModel = new ExpenseAnalyticsViewModel {
                CategoryBreakdowns = categoryBreakdowns.OrderByDescending(c => c.Total).ToList(),
                Categories = categories,
                StartDate = startDate,
                EndDate = endDate,
                TotalExpenses = total,
                ThisMonthTotal = thisMonthExpenses.Sum(e => e.Amount),
                LastMonthTotal = lastMonthExpenses.Sum(e => e.Amount),
                TopCategory = topCategory != null ? $"{topCategory.CategoryName} ({topCategory.Percentage:N0}%)" : "N/A"
            };

            return View(viewModel);
        }

        public async Task<IActionResult> HistoryPdf(int? categoryId, int? accountId, DateTime? startDate, DateTime? endDate) {
            var expenses = await _expenseRepository.GetAllExpensesAsync();

            if (categoryId.HasValue && categoryId > 0) {
                expenses = expenses.Where(e => e.CategoryId == categoryId.Value).ToList();
            }
            if (accountId.HasValue && accountId > 0) {
                expenses = expenses.Where(e => e.BankAccountId == accountId.Value).ToList();
            }
            if (startDate.HasValue) {
                expenses = expenses.Where(e => e.ExpenseDate >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                expenses = expenses.Where(e => e.ExpenseDate <= endDate.Value).ToList();
            }

            var viewModel = new ExpenseHistoryViewModel {
                Expenses = expenses,
                Categories = await _categoryRepository.GetAllCategoriesAsync(),
                Accounts = await _accountRepository.GetActiveAccountsAsync(),
                SelectedCategoryId = categoryId,
                SelectedAccountId = accountId,
                StartDate = startDate,
                EndDate = endDate,
                TotalExpenses = expenses.Sum(e => e.Amount)
            };

            var fileName = $"ExpenseHistory_{DateTime.Now:yyyyMMdd}.pdf";
            var pdfBytes = _pdfService.GenerateExpenseHistoryPdf(viewModel);
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
