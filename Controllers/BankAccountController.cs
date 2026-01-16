using Microsoft.AspNetCore.Mvc;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.Services;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Controllers {
    public class BankAccountController : Controller {
        private readonly IBankAccountRepository _accountRepository;
        private readonly IAccountTransferRepository _transferRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICourierRepository _courierRepository;
        private readonly ICashPurchaseRepository _cashPurchaseRepository;
        private readonly ICustomerAdvanceRepository _customerAdvanceRepository;
        private readonly IPdfService _pdfService;

        public BankAccountController(
            IBankAccountRepository accountRepository,
            IAccountTransferRepository transferRepository,
            IExpenseRepository expenseRepository,
            IPaymentRepository paymentRepository,
            ICourierRepository courierRepository,
            ICashPurchaseRepository cashPurchaseRepository,
            ICustomerAdvanceRepository customerAdvanceRepository,
            IPdfService pdfService) {
            _accountRepository = accountRepository;
            _transferRepository = transferRepository;
            _expenseRepository = expenseRepository;
            _paymentRepository = paymentRepository;
            _courierRepository = courierRepository;
            _cashPurchaseRepository = cashPurchaseRepository;
            _customerAdvanceRepository = customerAdvanceRepository;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index() {
            var accounts = await _accountRepository.GetAllAccountsAsync();
            var viewModel = new BankAccountViewModel {
                Accounts = accounts,
                TotalBalance = accounts.Sum(a => a.CurrentBalance)
            };
            return View(viewModel);
        }

        public IActionResult Create() {
            var viewModel = new BankAccountViewModel {
                Account = new BankAccount { OpeningDate = DateTime.Today, IsActive = true }
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BankAccountViewModel viewModel) {
            ModelState.Remove("Accounts");

            if (!ModelState.IsValid) {
                return View(viewModel);
            }

            viewModel.Account.CurrentBalance = viewModel.Account.OpeningBalance;
            await _accountRepository.AddAccountAsync(viewModel.Account);
            TempData["SuccessMessage"] = "Account created successfully.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id) {
            var account = await _accountRepository.GetAccountByIdAsync(id);
            if (account == null) {
                return NotFound();
            }

            var viewModel = new BankAccountViewModel {
                Account = account
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BankAccountViewModel viewModel) {
            ModelState.Remove("Accounts");

            if (!ModelState.IsValid) {
                return View(viewModel);
            }

            await _accountRepository.UpdateAccountAsync(viewModel.Account);
            TempData["SuccessMessage"] = "Account updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<JsonResult> GetAccountBalance(int accountId) {
            var balance = await _accountRepository.GetAccountBalanceAsync(accountId);
            return Json(new { success = true, balance = balance });
        }

        public async Task<IActionResult> Transfer() {
            var accounts = await _accountRepository.GetActiveAccountsAsync();
            var recentTransfers = await _transferRepository.GetAllTransfersAsync();

            var viewModel = new AccountTransferViewModel {
                Accounts = accounts,
                Transfer = new AccountTransfer { TransferDate = DateTime.Today },
                RecentTransfers = recentTransfers.Take(10).ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Transfer(AccountTransferViewModel viewModel) {
            ModelState.Remove("Transfer.FromAccount");
            ModelState.Remove("Transfer.ToAccount");
            ModelState.Remove("Accounts");
            ModelState.Remove("RecentTransfers");

            if (!ModelState.IsValid) {
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                viewModel.RecentTransfers = (await _transferRepository.GetAllTransfersAsync()).Take(10).ToList();
                return View(viewModel);
            }

            if (viewModel.Transfer.FromAccountId == viewModel.Transfer.ToAccountId) {
                ModelState.AddModelError("Transfer.ToAccountId", "Cannot transfer to the same account.");
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                viewModel.RecentTransfers = (await _transferRepository.GetAllTransfersAsync()).Take(10).ToList();
                return View(viewModel);
            }

            var fromAccount = await _accountRepository.GetAccountByIdAsync(viewModel.Transfer.FromAccountId);
            if (fromAccount == null || viewModel.Transfer.Amount > fromAccount.CurrentBalance) {
                ModelState.AddModelError("Transfer.Amount", $"Insufficient balance. Available: Rs. {fromAccount?.CurrentBalance:N2}");
                viewModel.Accounts = await _accountRepository.GetActiveAccountsAsync();
                viewModel.RecentTransfers = (await _transferRepository.GetAllTransfersAsync()).Take(10).ToList();
                return View(viewModel);
            }

            // Deduct from source account
            await _accountRepository.UpdateBalanceAsync(viewModel.Transfer.FromAccountId, -viewModel.Transfer.Amount);
            // Add to destination account
            await _accountRepository.UpdateBalanceAsync(viewModel.Transfer.ToAccountId, viewModel.Transfer.Amount);
            // Save transfer record
            viewModel.Transfer.CreatedAt = DateTime.Now;
            await _transferRepository.AddTransferAsync(viewModel.Transfer);

            TempData["SuccessMessage"] = "Transfer completed successfully.";
            return RedirectToAction("Transfer");
        }

        public async Task<IActionResult> Ledger(int? accountId, DateTime? startDate, DateTime? endDate) {
            var accounts = await _accountRepository.GetActiveAccountsAsync();
            var viewModel = new AccountLedgerViewModel {
                Accounts = accounts,
                SelectedAccountId = accountId,
                StartDate = startDate,
                EndDate = endDate
            };

            if (accountId.HasValue && accountId > 0) {
                var account = await _accountRepository.GetAccountByIdAsync(accountId.Value);
                viewModel.Account = account;

                var transactions = await BuildAccountLedger(accountId.Value, startDate, endDate);
                viewModel.Transactions = transactions;

                if (transactions.Any()) {
                    viewModel.OpeningBalance = account?.OpeningBalance ?? 0;
                    viewModel.ClosingBalance = transactions.Last().Balance;
                }
            }

            return View(viewModel);
        }

        private async Task<List<AccountLedgerEntryViewModel>> BuildAccountLedger(int accountId, DateTime? startDate, DateTime? endDate) {
            var entries = new List<AccountLedgerEntryViewModel>();
            var account = await _accountRepository.GetAccountByIdAsync(accountId);

            // Get all transactions
            var expenses = await _expenseRepository.GetExpensesByAccountAsync(accountId);
            var payments = await _paymentRepository.GetPaymentsByBankAccountAsync(accountId);
            var reconciliations = await _courierRepository.GetAllReconciliationsAsync();
            reconciliations = reconciliations.Where(r => r.BankAccountId == accountId).ToList();
            var transfers = await _transferRepository.GetTransfersByAccountAsync(accountId);
            var cashPurchases = await _cashPurchaseRepository.GetByAccountAsync(accountId);

            // Add opening balance entry (TypeOrder = 0, always first)
            entries.Add(new AccountLedgerEntryViewModel {
                Date = account.OpeningDate,
                TransactionType = "Opening",
                Description = "Opening Balance",
                Reference = "-",
                Debit = account.OpeningBalance,
                Credit = 0,
                Balance = account.OpeningBalance,
                EntityId = 0,
                TypeOrder = 0,
                CreatedAt = DateTime.MinValue // Ensure opening balance always comes first
            });

            // Add vendor payments (Credit - money going out to vendors)
            foreach (var payment in payments) {
                entries.Add(new AccountLedgerEntryViewModel {
                    Date = payment.PaymentDate,
                    TransactionType = "Vendor Payment",
                    Description = $"Payment to {payment.Vendor?.Name ?? "Unknown"}",
                    Reference = payment.Reference ?? "-",
                    Debit = 0,
                    Credit = payment.Amount,
                    Balance = 0,
                    EntityId = payment.PaymentId,
                    TypeOrder = 1,
                    CreatedAt = payment.CreatedAt
                });
            }

            // Add expenses (Credit - money going out)
            foreach (var expense in expenses) {
                entries.Add(new AccountLedgerEntryViewModel {
                    Date = expense.ExpenseDate,
                    TransactionType = "Expense",
                    Description = $"{expense.ExpenseCategory?.Name}: {expense.Description ?? "N/A"}",
                    Reference = expense.Reference ?? "-",
                    Debit = 0,
                    Credit = expense.Amount,
                    Balance = 0,
                    EntityId = expense.ExpenseId,
                    TypeOrder = 2,
                    CreatedAt = expense.CreatedAt
                });
            }

            // Add courier reconciliations (Debit - money coming in)
            foreach (var rec in reconciliations) {
                entries.Add(new AccountLedgerEntryViewModel {
                    Date = rec.ReconciliationDate,
                    TransactionType = "COD Deposit",
                    Description = $"COD from {rec.CourierCompany?.Name}",
                    Reference = rec.Reference ?? "-",
                    Debit = rec.NetAmount,
                    Credit = 0,
                    Balance = 0,
                    EntityId = rec.ReconciliationId,
                    TypeOrder = 3,
                    CreatedAt = rec.CreatedAt
                });
            }

            // Add transfers
            foreach (var transfer in transfers) {
                if (transfer.FromAccountId == accountId) {
                    entries.Add(new AccountLedgerEntryViewModel {
                        Date = transfer.TransferDate,
                        TransactionType = "Transfer Out",
                        Description = $"Transfer to {transfer.ToAccount?.AccountName}",
                        Reference = transfer.Reference ?? "-",
                        Debit = 0,
                        Credit = transfer.Amount,
                        Balance = 0,
                        EntityId = transfer.TransferId,
                        TypeOrder = 4,
                        CreatedAt = transfer.CreatedAt
                    });
                } else {
                    entries.Add(new AccountLedgerEntryViewModel {
                        Date = transfer.TransferDate,
                        TransactionType = "Transfer In",
                        Description = $"Transfer from {transfer.FromAccount?.AccountName}",
                        Reference = transfer.Reference ?? "-",
                        Debit = transfer.Amount,
                        Credit = 0,
                        Balance = 0,
                        EntityId = transfer.TransferId,
                        TypeOrder = 5,
                        CreatedAt = transfer.CreatedAt
                    });
                }
            }

            // Add cash purchases (Credit - money going out)
            foreach (var cashPurchase in cashPurchases) {
                entries.Add(new AccountLedgerEntryViewModel {
                    Date = cashPurchase.PurchaseDate,
                    TransactionType = "Cash Purchase",
                    Description = cashPurchase.Description ?? "Cash Purchase",
                    Reference = cashPurchase.Reference ?? "-",
                    Debit = 0,
                    Credit = cashPurchase.Amount,
                    Balance = 0,
                    EntityId = cashPurchase.CashPurchaseId,
                    TypeOrder = 6,
                    CreatedAt = cashPurchase.CreatedAt
                });
            }

            // Add customer advances (Debit - money coming in)
            var customerAdvances = await _customerAdvanceRepository.GetByAccountAsync(accountId);
            foreach (var advance in customerAdvances) {
                entries.Add(new AccountLedgerEntryViewModel {
                    Date = advance.AdvanceDate,
                    TransactionType = "Customer Advance",
                    Description = string.IsNullOrEmpty(advance.CustomerName)
                        ? (advance.Description ?? "Customer Advance")
                        : $"Advance from {advance.CustomerName}",
                    Reference = advance.Reference ?? "-",
                    Debit = advance.Amount,
                    Credit = 0,
                    Balance = 0,
                    EntityId = advance.CustomerAdvanceId,
                    TypeOrder = 7,
                    CreatedAt = advance.CreatedAt
                });
            }

            // Apply date filter
            if (startDate.HasValue) {
                entries = entries.Where(e => e.Date >= startDate.Value).ToList();
            }
            if (endDate.HasValue) {
                entries = entries.Where(e => e.Date <= endDate.Value).ToList();
            }

            // Sort by Date, then by CreatedAt (to show in exact chronological order)
            entries = entries
                .OrderBy(e => e.Date)
                .ThenBy(e => e.CreatedAt)
                .ToList();

            // Calculate running balance
            decimal runningBalance = 0;
            foreach (var entry in entries) {
                runningBalance += entry.Debit - entry.Credit;
                entry.Balance = runningBalance;
            }

            return entries;
        }

        public async Task<IActionResult> LedgerPdf(int? accountId, DateTime? startDate, DateTime? endDate) {
            var accounts = await _accountRepository.GetActiveAccountsAsync();
            var viewModel = new AccountLedgerViewModel {
                Accounts = accounts,
                SelectedAccountId = accountId,
                StartDate = startDate,
                EndDate = endDate
            };

            if (accountId.HasValue && accountId > 0) {
                var account = await _accountRepository.GetAccountByIdAsync(accountId.Value);
                viewModel.Account = account;

                var transactions = await BuildAccountLedger(accountId.Value, startDate, endDate);
                viewModel.Transactions = transactions;

                if (transactions.Any()) {
                    viewModel.OpeningBalance = account?.OpeningBalance ?? 0;
                    viewModel.ClosingBalance = transactions.Last().Balance;
                }
            }

            var fileName = $"AccountLedger_{viewModel.Account?.AccountName ?? "Report"}_{DateTime.Now:yyyyMMdd}.pdf";
            var pdfBytes = _pdfService.GenerateAccountLedgerPdf(viewModel);
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
