using Microsoft.AspNetCore.Mvc;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.Services;
using phoneCaseReworked.ViewModels;

namespace phoneCaseReworked.Controllers {
    public class PaymentController : Controller {
        private readonly IVendorRepository _vendorRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IBankAccountRepository _accountRepository;
        private readonly IPdfService _pdfService;

        public PaymentController(IVendorRepository vendorRepository, IPaymentRepository paymentRepository, IPurchaseRepository purchaseRepository, IBankAccountRepository accountRepository, IPdfService pdfService) {
            _vendorRepository = vendorRepository;
            _paymentRepository = paymentRepository;
            _purchaseRepository = purchaseRepository;
            _accountRepository = accountRepository;
            _pdfService = pdfService;
        }

        public async Task<IActionResult> MakePayment() {
            var viewModel = new PaymentViewModel {
                Vendors = await _vendorRepository.GetAllVendorsAsync(),
                BankAccounts = await _accountRepository.GetActiveAccountsAsync(),
                Payment = new Payment { PaymentDate = DateTime.Now }
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<JsonResult> GetAccountBalance(int accountId) {
            var balance = await _accountRepository.GetAccountBalanceAsync(accountId);
            return Json(new { success = true, balance = balance });
        }

        [HttpGet]
        public async Task<JsonResult> GetVendorCredit(int vendorId) {
            var vendor = await _vendorRepository.GetVendorByIdAsync(vendorId);
            if (vendor != null) {
                return Json(new { success = true, totalCredit = vendor.TotalCredit });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> SavePayment(PaymentViewModel viewModel) {
            ModelState.Remove("Payment.Vendor");
            ModelState.Remove("Payment.BankAccount");
            ModelState.Remove("BankAccounts");

            if (!ModelState.IsValid) {
                viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                return View("MakePayment", viewModel);
            }

            var vendor = await _vendorRepository.GetVendorByIdAsync(viewModel.Payment.VendorId);
            if (vendor == null) {
                ModelState.AddModelError("Payment.VendorId", "Vendor not found.");
                viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                return View("MakePayment", viewModel);
            }

            // Validate bank account if selected
            if (viewModel.Payment.BankAccountId.HasValue) {
                var account = await _accountRepository.GetAccountByIdAsync(viewModel.Payment.BankAccountId.Value);
                if (account == null || viewModel.Payment.Amount > account.CurrentBalance) {
                    ModelState.AddModelError("Payment.BankAccountId", $"Insufficient balance. Available: Rs. {account?.CurrentBalance:N2}");
                    viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                    viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                    return View("MakePayment", viewModel);
                }
            }

            decimal remainingVendorCredit = vendor.TotalCredit;
            if (viewModel.Payment.Amount > remainingVendorCredit) {
                ModelState.AddModelError("Payment.Amount", $"Payment cannot exceed vendor's total credit of Rs. {remainingVendorCredit:N2}.");
                viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                return View("MakePayment", viewModel);
            }

            decimal totalPurchasesTillDate = await _purchaseRepository.GetTotalPurchasesByVendorAsync(viewModel.Payment.VendorId, viewModel.Payment.PaymentDate);
            decimal totalPaymentsTillDate = await _paymentRepository.GetTotalPaymentsByVendorAsync(viewModel.Payment.VendorId, viewModel.Payment.PaymentDate);
            decimal remainingAmountTillDate = totalPurchasesTillDate - totalPaymentsTillDate;

            if (viewModel.Payment.Amount > remainingAmountTillDate) {
                ModelState.AddModelError("Payment.Amount", $"Payment cannot exceed Rs. {remainingAmountTillDate:N2}, which is the remaining amount available till {viewModel.Payment.PaymentDate:MM/dd/yyyy}.");
                viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                return View("MakePayment", viewModel);
            }

            // Deduct from bank account if selected
            if (viewModel.Payment.BankAccountId.HasValue) {
                await _accountRepository.UpdateBalanceAsync(viewModel.Payment.BankAccountId.Value, -viewModel.Payment.Amount);
            }

            vendor.TotalCredit -= viewModel.Payment.Amount;
            await _paymentRepository.AddPaymentAsync(new Payment {
                VendorId = viewModel.Payment.VendorId,
                BankAccountId = viewModel.Payment.BankAccountId,
                Amount = viewModel.Payment.Amount,
                PaymentDate = viewModel.Payment.PaymentDate,
                Reference = viewModel.Payment.Reference,
                Notes = viewModel.Payment.Notes,
                CreatedAt = DateTime.Now
            });

            await _vendorRepository.UpdateVendorAsync(vendor);
            TempData["SuccessMessage"] = "Payment recorded successfully.";
            return RedirectToAction("MakePayment");
        }

        public async Task<IActionResult> ViewPaymentHistory(int? vendorId) {
            var vendors = await _vendorRepository.GetAllVendorsAsync();
            var paymentHistory = new List<Payment>();
            Vendor? selectedVendor = null;

            if (vendorId.HasValue && vendorId > 0) {
                selectedVendor = await _vendorRepository.GetVendorByIdAsync(vendorId.Value);
                paymentHistory = await _paymentRepository.GetPaymentHistoryByVendorAsync(vendorId.Value);
            }

            var viewModel = new PaymentHistoryViewModel {
                Vendors = vendors,
                SelectedVendor = selectedVendor,
                SelectedVendorId = vendorId ?? 0,
                PaymentHistory = paymentHistory
            };

            return View(viewModel);
        }

        public async Task<IActionResult> PaymentHistoryPdf(int? vendorId) {
            var vendors = await _vendorRepository.GetAllVendorsAsync();
            var paymentHistory = new List<Payment>();
            Vendor? selectedVendor = null;

            if (vendorId.HasValue && vendorId > 0) {
                selectedVendor = await _vendorRepository.GetVendorByIdAsync(vendorId.Value);
                paymentHistory = await _paymentRepository.GetPaymentHistoryByVendorAsync(vendorId.Value);
            }

            var viewModel = new PaymentHistoryViewModel {
                Vendors = vendors,
                SelectedVendor = selectedVendor,
                SelectedVendorId = vendorId ?? 0,
                PaymentHistory = paymentHistory
            };

            var fileName = $"PaymentHistory_{selectedVendor?.Name ?? "Report"}_{DateTime.Now:yyyyMMdd}.pdf";
            var pdfBytes = _pdfService.GeneratePaymentHistoryPdf(viewModel);
            return File(pdfBytes, "application/pdf", fileName);
        }

        public async Task<IActionResult> Edit(int id) {
            var payment = await _paymentRepository.GetPaymentByIdAsync(id);
            if (payment == null) {
                return NotFound();
            }

            var viewModel = new PaymentViewModel {
                Vendors = await _vendorRepository.GetAllVendorsAsync(),
                BankAccounts = await _accountRepository.GetActiveAccountsAsync(),
                Payment = payment
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PaymentViewModel viewModel) {
            ModelState.Remove("Payment.Vendor");
            ModelState.Remove("Payment.BankAccount");
            ModelState.Remove("BankAccounts");
            ModelState.Remove("Vendors");

            if (!ModelState.IsValid) {
                viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            var existingPayment = await _paymentRepository.GetPaymentByIdAsync(viewModel.Payment.PaymentId);
            if (existingPayment == null) {
                return NotFound();
            }

            var newVendor = await _vendorRepository.GetVendorByIdAsync(viewModel.Payment.VendorId);
            if (newVendor == null) {
                ModelState.AddModelError("Payment.VendorId", "Vendor not found.");
                viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            // Step 1: Reverse old payment effects
            // Restore old bank account balance
            if (existingPayment.BankAccountId.HasValue) {
                await _accountRepository.UpdateBalanceAsync(existingPayment.BankAccountId.Value, existingPayment.Amount);
            }
            // Restore old vendor TotalCredit
            var oldVendor = await _vendorRepository.GetVendorByIdAsync(existingPayment.VendorId);
            if (oldVendor != null) {
                oldVendor.TotalCredit += existingPayment.Amount;
                await _vendorRepository.UpdateVendorAsync(oldVendor);
            }

            // Step 2: Validate new payment
            // Check bank account balance for new payment
            if (viewModel.Payment.BankAccountId.HasValue) {
                var account = await _accountRepository.GetAccountByIdAsync(viewModel.Payment.BankAccountId.Value);
                if (account == null || viewModel.Payment.Amount > account.CurrentBalance) {
                    // Revert the reversal
                    if (existingPayment.BankAccountId.HasValue) {
                        await _accountRepository.UpdateBalanceAsync(existingPayment.BankAccountId.Value, -existingPayment.Amount);
                    }
                    if (oldVendor != null) {
                        oldVendor.TotalCredit -= existingPayment.Amount;
                        await _vendorRepository.UpdateVendorAsync(oldVendor);
                    }
                    ModelState.AddModelError("Payment.BankAccountId", $"Insufficient balance. Available: Rs. {account?.CurrentBalance:N2}");
                    viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                    viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                    return View(viewModel);
                }
            }

            // Check vendor credit (re-fetch if vendor changed)
            if (viewModel.Payment.VendorId != existingPayment.VendorId) {
                newVendor = await _vendorRepository.GetVendorByIdAsync(viewModel.Payment.VendorId);
            }
            if (viewModel.Payment.Amount > newVendor!.TotalCredit) {
                // Revert the reversal
                if (existingPayment.BankAccountId.HasValue) {
                    await _accountRepository.UpdateBalanceAsync(existingPayment.BankAccountId.Value, -existingPayment.Amount);
                }
                if (oldVendor != null) {
                    oldVendor.TotalCredit -= existingPayment.Amount;
                    await _vendorRepository.UpdateVendorAsync(oldVendor);
                }
                ModelState.AddModelError("Payment.Amount", $"Payment cannot exceed vendor's total credit of Rs. {newVendor.TotalCredit:N2}.");
                viewModel.Vendors = await _vendorRepository.GetAllVendorsAsync();
                viewModel.BankAccounts = await _accountRepository.GetActiveAccountsAsync();
                return View(viewModel);
            }

            // Step 3: Apply new payment effects
            // Deduct from new bank account
            if (viewModel.Payment.BankAccountId.HasValue) {
                await _accountRepository.UpdateBalanceAsync(viewModel.Payment.BankAccountId.Value, -viewModel.Payment.Amount);
            }
            // Reduce new vendor TotalCredit
            newVendor.TotalCredit -= viewModel.Payment.Amount;
            await _vendorRepository.UpdateVendorAsync(newVendor);

            // Step 4: Update payment record
            existingPayment.VendorId = viewModel.Payment.VendorId;
            existingPayment.BankAccountId = viewModel.Payment.BankAccountId;
            existingPayment.Amount = viewModel.Payment.Amount;
            existingPayment.PaymentDate = viewModel.Payment.PaymentDate;
            existingPayment.Reference = viewModel.Payment.Reference;
            existingPayment.Notes = viewModel.Payment.Notes;
            await _paymentRepository.UpdatePaymentAsync(existingPayment);

            TempData["SuccessMessage"] = "Payment updated successfully.";
            return RedirectToAction("ViewPaymentHistory", new { vendorId = viewModel.Payment.VendorId });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int paymentId) {
            var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);
            if (payment == null) {
                TempData["ErrorMessage"] = "Payment not found.";
                return RedirectToAction("ViewPaymentHistory");
            }

            // Reverse bank account balance
            if (payment.BankAccountId.HasValue) {
                await _accountRepository.UpdateBalanceAsync(payment.BankAccountId.Value, payment.Amount);
            }

            // Restore vendor TotalCredit
            var vendor = await _vendorRepository.GetVendorByIdAsync(payment.VendorId);
            if (vendor != null) {
                vendor.TotalCredit += payment.Amount;
                await _vendorRepository.UpdateVendorAsync(vendor);
            }

            // Delete payment
            await _paymentRepository.DeletePaymentAsync(payment);

            TempData["SuccessMessage"] = "Payment deleted successfully.";
            return RedirectToAction("ViewPaymentHistory", new { vendorId = payment.VendorId });
        }
    }
}
