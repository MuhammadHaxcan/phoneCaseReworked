using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.Services;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Controllers {
    public class VendorController : Controller {
        private readonly IVendorRepository _vendorRepository;
        private readonly PhoneCaseDbContext _context;
        private readonly IPdfService _pdfService;

        public VendorController(IVendorRepository vendorRepository, PhoneCaseDbContext context, IPdfService pdfService) {
            _vendorRepository = vendorRepository;
            _context = context;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> Index() {
            var vendors = await _vendorRepository.GetAllVendorsAsync();
            return View(new VendorViewModel { Vendors = vendors, NewVendor = new Vendor() });
        }

        [HttpPost]
        public async Task<IActionResult> AddVendor(Vendor newVendor) {
            if (!ModelState.IsValid) {
                TempData["ErrorMessage"] = "Please correct the form errors.";
                return RedirectToAction("Index");
            }

            if (await _vendorRepository.VendorExistsAsync(newVendor.Name)) {
                TempData["ErrorMessage"] = "Vendor already exists in the database.";
                return RedirectToAction("Index");
            }

            newVendor.TotalCredit = 0.00m;
            await _vendorRepository.AddVendorAsync(newVendor);

            TempData["SuccessMessage"] = "Vendor added successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Statement(int? vendorId, DateTime? startDate, DateTime? endDate) {
            var vendors = await _vendorRepository.GetAllVendorsAsync();
            var viewModel = new VendorStatementViewModel {
                Vendors = vendors,
                SelectedVendorId = vendorId,
                StartDate = startDate,
                EndDate = endDate
            };

            if (vendorId.HasValue && vendorId > 0) {
                viewModel.SelectedVendor = await _vendorRepository.GetVendorByIdAsync(vendorId.Value);
                viewModel.Transactions = await BuildVendorStatement(vendorId.Value, startDate, endDate);

                if (viewModel.Transactions.Any()) {
                    viewModel.TotalDebit = viewModel.Transactions.Sum(t => t.Debit);
                    viewModel.TotalCredit = viewModel.Transactions.Sum(t => t.Credit);
                    viewModel.ClosingBalance = viewModel.Transactions.Last().RemainingBalance;
                }
            }

            return View(viewModel);
        }

        private async Task<List<LedgerTransactionViewModel>> BuildVendorStatement(int vendorId, DateTime? startDate, DateTime? endDate) {
            var purchasesQuery = _context.Purchases
                .Where(p => p.VendorId == vendorId);

            var paymentsQuery = _context.Payments
                .Where(p => p.VendorId == vendorId);

            // Apply date filters
            if (startDate.HasValue) {
                purchasesQuery = purchasesQuery.Where(p => p.PurchaseDate >= startDate.Value);
                paymentsQuery = paymentsQuery.Where(p => p.PaymentDate >= startDate.Value);
            }
            if (endDate.HasValue) {
                purchasesQuery = purchasesQuery.Where(p => p.PurchaseDate <= endDate.Value);
                paymentsQuery = paymentsQuery.Where(p => p.PaymentDate <= endDate.Value);
            }

            var purchases = await purchasesQuery
                .Include(p => p.Product)
                .Select(p => new LedgerTransactionViewModel {
                    Date = p.PurchaseDate.Date,
                    Description = $"Purchase - {p.Product!.Model!.Name}",
                    Debit = p.Quantity * p.UnitPrice,
                    Credit = 0,
                    TransactionType = "purchase",
                    PurchaseIds = new List<int> { p.PurchaseId }
                })
                .ToListAsync();

            var payments = await paymentsQuery
                .Select(p => new LedgerTransactionViewModel {
                    Date = p.PaymentDate.Date,
                    Description = $"Payment - {(p.Reference ?? "No Reference")}",
                    Debit = 0,
                    Credit = p.Amount,
                    TransactionType = "payment",
                    PurchaseIds = new List<int>()
                })
                .ToListAsync();

            var transactions = purchases.Concat(payments)
                .OrderBy(t => t.Date)
                .ThenBy(t => t.TransactionType == "purchase" ? 0 : 1) // Purchases before payments on same day
                .ToList();

            // Calculate running balance
            decimal runningBalance = 0;
            foreach (var transaction in transactions) {
                runningBalance += transaction.Debit - transaction.Credit;
                transaction.RemainingBalance = runningBalance;
            }

            return transactions;
        }

        public async Task<IActionResult> StatementPdf(int? vendorId, DateTime? startDate, DateTime? endDate) {
            if (!vendorId.HasValue || vendorId <= 0) {
                return RedirectToAction("Statement");
            }

            var vendor = await _vendorRepository.GetVendorByIdAsync(vendorId.Value);
            if (vendor == null) {
                return NotFound("Vendor not found.");
            }

            var transactions = await BuildVendorStatement(vendorId.Value, startDate, endDate);

            var viewModel = new VendorStatementViewModel {
                SelectedVendor = vendor,
                SelectedVendorId = vendorId,
                StartDate = startDate,
                EndDate = endDate,
                Transactions = transactions,
                TotalDebit = transactions.Sum(t => t.Debit),
                TotalCredit = transactions.Sum(t => t.Credit),
                ClosingBalance = transactions.Any() ? transactions.Last().RemainingBalance : 0
            };

            var fileName = $"VendorStatement_{vendor.Name}_{DateTime.Now:yyyyMMdd}.pdf";
            var pdfBytes = _pdfService.GenerateVendorStatementPdf(viewModel);
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
