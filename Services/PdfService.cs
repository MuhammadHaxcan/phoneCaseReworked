using phoneCaseReworked.Controllers;
using phoneCaseReworked.Models;
using phoneCaseReworked.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace phoneCaseReworked.Services
{
    public class PdfService : IPdfService
    {
        private const string CompanyName = "CASE DRIP";
        private const string CurrencySymbol = "Rs.";

        public byte[] GenerateAccountLedgerPdf(AccountLedgerViewModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, "Account Ledger",
                        model.Account?.AccountName,
                        model.StartDate, model.EndDate));

                    page.Content().Element(c => ComposeAccountLedgerContent(c, model));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GenerateVendorLedgerPdf(List<LedgerTransactionViewModel> transactions, Vendor vendor, DateTime? startDate, DateTime? endDate)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, "Vendor Ledger",
                        vendor?.Name, startDate, endDate));

                    page.Content().Element(c => ComposeVendorLedgerContent(c, transactions, vendor));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GenerateBusinessStatsPdf(StatsViewModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, "Business Overview",
                        null, model.StartDate, model.EndDate));

                    page.Content().Element(c => ComposeBusinessStatsContent(c, model));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GenerateExpenseHistoryPdf(ExpenseHistoryViewModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    var filterInfo = GetExpenseFilterInfo(model);
                    page.Header().Element(c => ComposeHeader(c, "Expense History",
                        filterInfo, model.StartDate, model.EndDate));

                    page.Content().Element(c => ComposeExpenseHistoryContent(c, model));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GenerateCourierHistoryPdf(CourierReconciliationHistoryViewModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    var courierName = model.SelectedCourierId.HasValue
                        ? model.Couriers.FirstOrDefault(c => c.CourierCompanyId == model.SelectedCourierId)?.Name
                        : null;
                    page.Header().Element(c => ComposeHeader(c, "COD Payment History",
                        courierName, model.StartDate, model.EndDate));

                    page.Content().Element(c => ComposeCourierHistoryContent(c, model));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GeneratePaymentHistoryPdf(PaymentHistoryViewModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, "Vendor Payment History",
                        model.SelectedVendor?.Name, null, null));

                    page.Content().Element(c => ComposePaymentHistoryContent(c, model));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GeneratePurchaseHistoryPdf(VendorPurchaseHistoryViewModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, "Vendor Purchase History",
                        model.SelectedVendor?.Name, null, null));

                    page.Content().Element(c => ComposePurchaseHistoryContent(c, model));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        public byte[] GenerateVendorStatementPdf(VendorStatementViewModel model)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(c => ComposeHeader(c, "Vendor Statement",
                        model.SelectedVendor?.Name, model.StartDate, model.EndDate));

                    page.Content().Element(c => ComposeVendorStatementContent(c, model));

                    page.Footer().Element(ComposeFooter);
                });
            }).GeneratePdf();
        }

        // Common Header Component
        private void ComposeHeader(IContainer container, string title, string? filterInfo, DateTime? startDate, DateTime? endDate)
        {
            container.Column(column =>
            {
                column.Item().BorderBottom(2).BorderColor(Colors.Grey.Darken2).PaddingBottom(10).Column(inner =>
                {
                    inner.Item().Text(CompanyName).Bold().FontSize(16).FontColor(Colors.Grey.Darken3);
                    inner.Item().Text(title).FontSize(14).FontColor(Colors.Grey.Darken1);

                    if (!string.IsNullOrEmpty(filterInfo))
                    {
                        inner.Item().Text(filterInfo).FontSize(10).FontColor(Colors.Grey.Medium);
                    }

                    if (startDate.HasValue || endDate.HasValue)
                    {
                        var dateRange = GetDateRangeText(startDate, endDate);
                        inner.Item().Text(dateRange).FontSize(10).FontColor(Colors.Grey.Medium);
                    }
                });

                column.Item().PaddingTop(10);
            });
        }

        // Common Footer Component
        private void ComposeFooter(IContainer container)
        {
            container.BorderTop(1).BorderColor(Colors.Grey.Lighten1).PaddingTop(5).Row(row =>
            {
                row.RelativeItem().Text($"Generated on: {DateTime.Now:dd MMM yyyy, hh:mm tt}").FontSize(8).FontColor(Colors.Grey.Medium);
                row.RelativeItem().AlignRight().Text(text =>
                {
                    text.Span("Page ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                    text.Span(" of ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
        }

        // Account Ledger Content
        private void ComposeAccountLedgerContent(IContainer container, AccountLedgerViewModel model)
        {
            container.Column(column =>
            {
                // Summary Cards
                column.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Account", model.Account?.AccountName ?? "N/A", Colors.Blue.Medium));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Opening Balance", FormatCurrency(model.OpeningBalance), Colors.Grey.Darken1));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Closing Balance", FormatCurrency(model.ClosingBalance), Colors.Green.Darken1));
                });

                column.Item().PaddingVertical(15);

                // Transactions Table
                if (model.Transactions.Any())
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(70);  // Date
                            columns.RelativeColumn(2);   // Type
                            columns.RelativeColumn(3);   // Description
                            columns.RelativeColumn(1.5f);   // Reference
                            columns.RelativeColumn(1.5f);   // Debit
                            columns.RelativeColumn(1.5f);   // Credit
                            columns.RelativeColumn(1.5f);   // Balance
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeaderStyle).Text("Date");
                            header.Cell().Element(CellHeaderStyle).Text("Type");
                            header.Cell().Element(CellHeaderStyle).Text("Description");
                            header.Cell().Element(CellHeaderStyle).Text("Reference");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Debit");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Credit");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Balance");
                        });

                        foreach (var tx in model.Transactions)
                        {
                            table.Cell().Element(CellStyle).Text(tx.Date.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(tx.TransactionType);
                            table.Cell().Element(CellStyle).Text(tx.Description ?? "-");
                            table.Cell().Element(CellStyle).Text(tx.Reference ?? "-");
                            table.Cell().Element(CellStyle).AlignRight().Text(tx.Debit > 0 ? FormatCurrency(tx.Debit) : "-").FontColor(Colors.Red.Darken1);
                            table.Cell().Element(CellStyle).AlignRight().Text(tx.Credit > 0 ? FormatCurrency(tx.Credit) : "-").FontColor(Colors.Green.Darken1);
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(tx.Balance)).Bold();
                        }
                    });

                    column.Item().PaddingTop(10).Text($"Total Transactions: {model.Transactions.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No transactions found."));
                }
            });
        }

        // Vendor Ledger Content
        private void ComposeVendorLedgerContent(IContainer container, List<LedgerTransactionViewModel> transactions, Vendor vendor)
        {
            container.Column(column =>
            {
                var totalDebit = transactions.Sum(t => t.Debit);
                var totalCredit = transactions.Sum(t => t.Credit);
                var finalBalance = transactions.LastOrDefault()?.RemainingBalance ?? 0;

                // Summary Cards
                column.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Purchases", FormatCurrency(totalDebit), Colors.Blue.Medium));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Payments", FormatCurrency(totalCredit), Colors.Green.Darken1));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Remaining Credit", FormatCurrency(finalBalance), Colors.Red.Darken1));
                });

                column.Item().PaddingVertical(15);

                // Transactions Table
                if (transactions.Any())
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(70);  // Date
                            columns.RelativeColumn(3);   // Description
                            columns.RelativeColumn(1.5f);   // Debit
                            columns.RelativeColumn(1.5f);   // Credit
                            columns.RelativeColumn(1.5f);   // Balance
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeaderStyle).Text("Date");
                            header.Cell().Element(CellHeaderStyle).Text("Description");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Debit (Purchase)");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Credit (Payment)");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Balance");
                        });

                        foreach (var tx in transactions)
                        {
                            table.Cell().Element(CellStyle).Text(tx.Date.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(tx.Description ?? "-");
                            table.Cell().Element(CellStyle).AlignRight().Text(tx.Debit > 0 ? FormatCurrency(tx.Debit) : "-").FontColor(Colors.Red.Darken1);
                            table.Cell().Element(CellStyle).AlignRight().Text(tx.Credit > 0 ? FormatCurrency(tx.Credit) : "-").FontColor(Colors.Green.Darken1);
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(tx.RemainingBalance)).Bold();
                        }

                        // Footer row
                        table.Cell().Element(CellFooterStyle).Text("Total");
                        table.Cell().Element(CellFooterStyle).Text("");
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(totalDebit)).FontColor(Colors.Red.Darken1);
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(totalCredit)).FontColor(Colors.Green.Darken1);
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(finalBalance)).Bold();
                    });

                    column.Item().PaddingTop(10).Text($"Total Transactions: {transactions.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No transactions found."));
                }
            });
        }

        // Business Stats Content
        private void ComposeBusinessStatsContent(IContainer container, StatsViewModel model)
        {
            container.Column(column =>
            {
                // Summary Cards
                column.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Purchases", FormatCurrency(model.CumulativeTotalPurchases), Colors.Blue.Medium));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Payments", FormatCurrency(model.CumulativeTotalPayments), Colors.Green.Darken1));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Outstanding Credit", FormatCurrency(model.CumulativeRemainingCredit), Colors.Red.Darken1));
                });

                column.Item().PaddingVertical(15);

                // Vendor Breakdown Table
                if (model.VendorData.Any())
                {
                    column.Item().Text("Vendor Breakdown").Bold().FontSize(12);
                    column.Item().PaddingTop(5);

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);   // Vendor
                            columns.RelativeColumn(2);   // Purchases
                            columns.RelativeColumn(2);   // Payments
                            columns.RelativeColumn(2);   // Credit
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeaderStyle).Text("Vendor");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Total Purchases");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Total Payments");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Remaining Credit");
                        });

                        foreach (var vendor in model.VendorData)
                        {
                            table.Cell().Element(CellStyle).Text(vendor.VendorName);
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(vendor.TotalPurchases));
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(vendor.TotalPayments)).FontColor(Colors.Green.Darken1);
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(vendor.RemainingCredit)).FontColor(Colors.Red.Darken1);
                        }

                        // Footer row
                        table.Cell().Element(CellFooterStyle).Text("Total");
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.CumulativeTotalPurchases));
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.CumulativeTotalPayments)).FontColor(Colors.Green.Darken1);
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.CumulativeRemainingCredit)).FontColor(Colors.Red.Darken1);
                    });

                    column.Item().PaddingTop(10).Text($"Total Vendors: {model.VendorData.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No vendor data found."));
                }
            });
        }

        // Expense History Content
        private void ComposeExpenseHistoryContent(IContainer container, ExpenseHistoryViewModel model)
        {
            container.Column(column =>
            {
                // Summary Card
                column.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Expenses", FormatCurrency(model.TotalExpenses), Colors.Red.Darken1));
                    row.RelativeItem();
                    row.RelativeItem();
                });

                column.Item().PaddingVertical(15);

                // Expenses Table
                if (model.Expenses.Any())
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(70);  // Date
                            columns.RelativeColumn(2);   // Category
                            columns.RelativeColumn(3);   // Description
                            columns.RelativeColumn(2);   // Account
                            columns.RelativeColumn(1.5f);   // Reference
                            columns.RelativeColumn(1.5f);   // Amount
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeaderStyle).Text("Date");
                            header.Cell().Element(CellHeaderStyle).Text("Category");
                            header.Cell().Element(CellHeaderStyle).Text("Description");
                            header.Cell().Element(CellHeaderStyle).Text("Account");
                            header.Cell().Element(CellHeaderStyle).Text("Reference");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Amount");
                        });

                        foreach (var expense in model.Expenses)
                        {
                            table.Cell().Element(CellStyle).Text(expense.ExpenseDate.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(expense.ExpenseCategory?.Name ?? "-");
                            table.Cell().Element(CellStyle).Text(expense.Description ?? "-");
                            table.Cell().Element(CellStyle).Text(expense.BankAccount?.AccountName ?? "-");
                            table.Cell().Element(CellStyle).Text(expense.Reference ?? "-");
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(expense.Amount)).FontColor(Colors.Red.Darken1);
                        }

                        // Footer row
                        table.Cell().ColumnSpan(5).Element(CellFooterStyle).Text("Total");
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.TotalExpenses)).FontColor(Colors.Red.Darken1);
                    });

                    column.Item().PaddingTop(10).Text($"Total Expenses: {model.Expenses.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No expenses found."));
                }
            });
        }

        // Courier History Content
        private void ComposeCourierHistoryContent(IContainer container, CourierReconciliationHistoryViewModel model)
        {
            container.Column(column =>
            {
                // Summary Cards
                column.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total COD Collected", FormatCurrency(model.TotalCODAmount), Colors.Blue.Medium));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Courier Charges", FormatCurrency(model.TotalCharges), Colors.Red.Darken1));
                    row.ConstantItem(10);
                    row.RelativeItem().Element(c => ComposeSummaryCard(c, "Net Amount Received", FormatCurrency(model.TotalNetAmount), Colors.Green.Darken1));
                });

                column.Item().PaddingVertical(15);

                // Reconciliations Table
                if (model.Reconciliations.Any())
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(70);  // Date
                            columns.RelativeColumn(2);   // Courier
                            columns.RelativeColumn(2);   // Account
                            columns.RelativeColumn(1.5f);   // COD Amount
                            columns.RelativeColumn(1.5f);   // Charges
                            columns.RelativeColumn(1.5f);   // Net Amount
                            columns.RelativeColumn(1.5f);   // Reference
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeaderStyle).Text("Date");
                            header.Cell().Element(CellHeaderStyle).Text("Courier");
                            header.Cell().Element(CellHeaderStyle).Text("Account");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("COD Amount");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Charges");
                            header.Cell().Element(CellHeaderStyle).AlignRight().Text("Net Amount");
                            header.Cell().Element(CellHeaderStyle).Text("Reference");
                        });

                        foreach (var rec in model.Reconciliations)
                        {
                            table.Cell().Element(CellStyle).Text(rec.ReconciliationDate.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellStyle).Text(rec.CourierCompany?.Name ?? "-");
                            table.Cell().Element(CellStyle).Text(rec.BankAccount?.AccountName ?? "-");
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(rec.TotalCODAmount));
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(rec.CourierCharges)).FontColor(Colors.Red.Darken1);
                            table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(rec.NetAmount)).FontColor(Colors.Green.Darken1).Bold();
                            table.Cell().Element(CellStyle).Text(rec.Reference ?? "-");
                        }

                        // Footer row
                        table.Cell().ColumnSpan(3).Element(CellFooterStyle).Text("Total");
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.TotalCODAmount));
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.TotalCharges)).FontColor(Colors.Red.Darken1);
                        table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.TotalNetAmount)).FontColor(Colors.Green.Darken1);
                        table.Cell().Element(CellFooterStyle).Text("");
                    });

                    column.Item().PaddingTop(10).Text($"Total Reconciliations: {model.Reconciliations.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No COD payments found."));
                }
            });
        }

        // Payment History Content
        private void ComposePaymentHistoryContent(IContainer container, PaymentHistoryViewModel model)
        {
            container.Column(column =>
            {
                if (model.SelectedVendor != null)
                {
                    var totalPayments = model.PaymentHistory.Sum(p => p.Amount);

                    // Summary Cards
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Vendor", model.SelectedVendor.Name, Colors.Blue.Medium));
                        row.ConstantItem(10);
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Payments", FormatCurrency(totalPayments), Colors.Green.Darken1));
                        row.ConstantItem(10);
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Remaining Credit", FormatCurrency(model.SelectedVendor.TotalCredit), Colors.Red.Darken1));
                    });

                    column.Item().PaddingVertical(15);

                    // Payments Table
                    if (model.PaymentHistory.Any())
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100);  // Date
                                columns.RelativeColumn(3);    // Reference
                                columns.RelativeColumn(2);    // Amount
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellHeaderStyle).Text("Date");
                                header.Cell().Element(CellHeaderStyle).Text("Reference");
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Amount Paid");
                            });

                            foreach (var payment in model.PaymentHistory)
                            {
                                table.Cell().Element(CellStyle).Text(payment.PaymentDate.ToString("dd/MM/yyyy"));
                                table.Cell().Element(CellStyle).Text(payment.Reference ?? "-");
                                table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(payment.Amount)).FontColor(Colors.Green.Darken1);
                            }

                            // Footer row
                            table.Cell().ColumnSpan(2).Element(CellFooterStyle).Text("Total");
                            table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(totalPayments)).FontColor(Colors.Green.Darken1);
                        });

                        column.Item().PaddingTop(10).Text($"Total Payments: {model.PaymentHistory.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                    }
                    else
                    {
                        column.Item().Element(c => ComposeNoDataMessage(c, "No payments found for this vendor."));
                    }
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No vendor selected."));
                }
            });
        }

        // Purchase History Content
        private void ComposePurchaseHistoryContent(IContainer container, VendorPurchaseHistoryViewModel model)
        {
            container.Column(column =>
            {
                if (model.SelectedVendor != null)
                {
                    var totalPurchaseAmount = model.PurchaseHistory.Sum(p => p.Quantity * p.UnitPrice);
                    var totalQuantity = model.PurchaseHistory.Sum(p => p.Quantity);

                    // Summary Cards
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Vendor", model.SelectedVendor.Name, Colors.Blue.Medium));
                        row.ConstantItem(10);
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Purchase Amount", FormatCurrency(totalPurchaseAmount), Colors.Blue.Darken1));
                        row.ConstantItem(10);
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Outstanding Credit", FormatCurrency(model.SelectedVendor.TotalCredit), Colors.Red.Darken1));
                    });

                    column.Item().PaddingVertical(15);

                    // Purchases Table
                    if (model.PurchaseHistory.Any())
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(70);  // Date
                                columns.RelativeColumn(3);   // Product
                                columns.RelativeColumn(1.2f);   // Quantity
                                columns.RelativeColumn(1.5f);   // Unit Price
                                columns.RelativeColumn(1.5f);   // Total
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellHeaderStyle).Text("Date");
                                header.Cell().Element(CellHeaderStyle).Text("Product Name");
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Quantity");
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Unit Price");
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Total Price");
                            });

                            foreach (var purchase in model.PurchaseHistory)
                            {
                                var totalPrice = purchase.Quantity * purchase.UnitPrice;
                                table.Cell().Element(CellStyle).Text(purchase.PurchaseDate.ToString("dd/MM/yyyy"));
                                table.Cell().Element(CellStyle).Text(purchase.Product?.CaseName ?? "Unknown Product");
                                table.Cell().Element(CellStyle).AlignRight().Text(purchase.Quantity.ToString());
                                table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(purchase.UnitPrice));
                                table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(totalPrice)).FontColor(Colors.Blue.Darken1);
                            }

                            // Footer row
                            table.Cell().ColumnSpan(2).Element(CellFooterStyle).Text("Total");
                            table.Cell().Element(CellFooterStyle).AlignRight().Text(totalQuantity.ToString());
                            table.Cell().Element(CellFooterStyle).AlignRight().Text("");
                            table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(totalPurchaseAmount)).FontColor(Colors.Blue.Darken1);
                        });

                        column.Item().PaddingTop(10).Text($"Total Purchases: {model.PurchaseHistory.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                    }
                    else
                    {
                        column.Item().Element(c => ComposeNoDataMessage(c, "No purchases found for this vendor."));
                    }
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No vendor selected."));
                }
            });
        }

        // Vendor Statement Content
        private void ComposeVendorStatementContent(IContainer container, VendorStatementViewModel model)
        {
            container.Column(column =>
            {
                if (model.SelectedVendor != null)
                {
                    // Summary Cards
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Purchases (Debit)", FormatCurrency(model.TotalDebit), Colors.Blue.Medium));
                        row.ConstantItem(10);
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Total Payments (Credit)", FormatCurrency(model.TotalCredit), Colors.Green.Darken1));
                        row.ConstantItem(10);
                        row.RelativeItem().Element(c => ComposeSummaryCard(c, "Closing Balance", FormatCurrency(model.ClosingBalance), Colors.Red.Darken1));
                    });

                    column.Item().PaddingVertical(15);

                    // Transactions Table
                    if (model.Transactions.Any())
                    {
                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(70);  // Date
                                columns.RelativeColumn(3);   // Description
                                columns.RelativeColumn(1.5f);   // Debit
                                columns.RelativeColumn(1.5f);   // Credit
                                columns.RelativeColumn(1.5f);   // Balance
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellHeaderStyle).Text("Date");
                                header.Cell().Element(CellHeaderStyle).Text("Description");
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Debit (Purchase)");
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Credit (Payment)");
                                header.Cell().Element(CellHeaderStyle).AlignRight().Text("Balance");
                            });

                            foreach (var tx in model.Transactions)
                            {
                                table.Cell().Element(CellStyle).Text(tx.Date.ToString("dd/MM/yyyy"));
                                table.Cell().Element(CellStyle).Text(tx.Description ?? "-");
                                table.Cell().Element(CellStyle).AlignRight().Text(tx.Debit > 0 ? FormatCurrency(tx.Debit) : "-").FontColor(Colors.Red.Darken1);
                                table.Cell().Element(CellStyle).AlignRight().Text(tx.Credit > 0 ? FormatCurrency(tx.Credit) : "-").FontColor(Colors.Green.Darken1);
                                table.Cell().Element(CellStyle).AlignRight().Text(FormatCurrency(tx.RemainingBalance)).Bold();
                            }

                            // Footer row
                            table.Cell().Element(CellFooterStyle).Text("Total");
                            table.Cell().Element(CellFooterStyle).Text("");
                            table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.TotalDebit)).FontColor(Colors.Red.Darken1);
                            table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.TotalCredit)).FontColor(Colors.Green.Darken1);
                            table.Cell().Element(CellFooterStyle).AlignRight().Text(FormatCurrency(model.ClosingBalance)).Bold();
                        });

                        column.Item().PaddingTop(10).Text($"Total Transactions: {model.Transactions.Count}").FontSize(9).FontColor(Colors.Grey.Medium);
                    }
                    else
                    {
                        column.Item().Element(c => ComposeNoDataMessage(c, "No transactions found for the selected date range."));
                    }
                }
                else
                {
                    column.Item().Element(c => ComposeNoDataMessage(c, "No vendor selected."));
                }
            });
        }

        // Helper: Summary Card Component
        private void ComposeSummaryCard(IContainer container, string title, string value, string color)
        {
            container.Border(1).BorderColor(Colors.Grey.Lighten2).Background(Colors.Grey.Lighten4)
                .Padding(10).Column(column =>
                {
                    column.Item().Text(title).FontSize(9).FontColor(Colors.Grey.Darken1);
                    column.Item().Text(value).FontSize(12).Bold().FontColor(color);
                });
        }

        // Helper: No Data Message
        private void ComposeNoDataMessage(IContainer container, string message)
        {
            container.Background(Colors.Blue.Lighten4).Padding(15).AlignCenter()
                .Text(message).FontSize(11).FontColor(Colors.Blue.Darken2);
        }

        // Helper: Format Currency
        private string FormatCurrency(decimal amount)
        {
            return $"{CurrencySymbol} {amount:N2}";
        }

        // Helper: Get Date Range Text
        private string GetDateRangeText(DateTime? startDate, DateTime? endDate)
        {
            if (startDate.HasValue && endDate.HasValue)
                return $"Period: {startDate.Value:dd MMM yyyy} to {endDate.Value:dd MMM yyyy}";
            if (startDate.HasValue)
                return $"From: {startDate.Value:dd MMM yyyy}";
            if (endDate.HasValue)
                return $"Until: {endDate.Value:dd MMM yyyy}";
            return string.Empty;
        }

        // Helper: Get Expense Filter Info
        private string? GetExpenseFilterInfo(ExpenseHistoryViewModel model)
        {
            var parts = new List<string>();
            if (model.SelectedCategoryId.HasValue)
            {
                var category = model.Categories.FirstOrDefault(c => c.CategoryId == model.SelectedCategoryId);
                if (category != null) parts.Add($"Category: {category.Name}");
            }
            if (model.SelectedAccountId.HasValue)
            {
                var account = model.Accounts.FirstOrDefault(a => a.BankAccountId == model.SelectedAccountId);
                if (account != null) parts.Add($"Account: {account.AccountName}");
            }
            return parts.Any() ? string.Join(" | ", parts) : null;
        }

        // Table Cell Styles
        private IContainer CellHeaderStyle(IContainer container)
        {
            return container.Background(Colors.Grey.Darken3).Padding(5).DefaultTextStyle(x => x.FontColor(Colors.White).Bold().FontSize(9));
        }

        private IContainer CellStyle(IContainer container)
        {
            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).DefaultTextStyle(x => x.FontSize(9));
        }

        private IContainer CellFooterStyle(IContainer container)
        {
            return container.Background(Colors.Grey.Lighten3).Padding(5).DefaultTextStyle(x => x.Bold().FontSize(9));
        }
    }
}
