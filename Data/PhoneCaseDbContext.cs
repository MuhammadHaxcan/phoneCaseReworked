using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace phoneCaseReworked.Models {
    public class PhoneCaseDbContext : DbContext {
        public PhoneCaseDbContext(DbContextOptions<PhoneCaseDbContext> options) : base(options) { }

        // DbSets for each model
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PhoneModel> PhoneModels { get; set; }
        public DbSet<CaseManufacturer> CaseManufacturers { get; set; }

        // Financial module DbSets
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<CourierCompany> CourierCompanies { get; set; }
        public DbSet<CourierReconciliation> CourierReconciliations { get; set; }
        public DbSet<AccountTransfer> AccountTransfers { get; set; }
        public DbSet<CashPurchase> CashPurchases { get; set; }
        public DbSet<CustomerAdvance> CustomerAdvances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {

            // Purchase → Vendor
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Vendor)
                .WithMany()
                .HasForeignKey(p => p.VendorId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent accidental deletions.

            // Purchase → Product
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Product)
                .WithMany()
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // If a product is deleted, remove purchases.

            // Payment → Vendor
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Vendor)
                .WithMany()
                .HasForeignKey(p => p.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment → BankAccount (optional)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.BankAccount)
                .WithMany()
                .HasForeignKey(p => p.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense → BankAccount
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.BankAccount)
                .WithMany()
                .HasForeignKey(e => e.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense → ExpenseCategory
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.ExpenseCategory)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // CourierReconciliation → CourierCompany
            modelBuilder.Entity<CourierReconciliation>()
                .HasOne(c => c.CourierCompany)
                .WithMany()
                .HasForeignKey(c => c.CourierCompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // CourierReconciliation → BankAccount
            modelBuilder.Entity<CourierReconciliation>()
                .HasOne(c => c.BankAccount)
                .WithMany()
                .HasForeignKey(c => c.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // AccountTransfer → FromAccount
            modelBuilder.Entity<AccountTransfer>()
                .HasOne(t => t.FromAccount)
                .WithMany()
                .HasForeignKey(t => t.FromAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // AccountTransfer → ToAccount
            modelBuilder.Entity<AccountTransfer>()
                .HasOne(t => t.ToAccount)
                .WithMany()
                .HasForeignKey(t => t.ToAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // CashPurchase → BankAccount
            modelBuilder.Entity<CashPurchase>()
                .HasOne(c => c.BankAccount)
                .WithMany()
                .HasForeignKey(c => c.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // CustomerAdvance → BankAccount
            modelBuilder.Entity<CustomerAdvance>()
                .HasOne(a => a.BankAccount)
                .WithMany()
                .HasForeignKey(a => a.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product → PhoneModel
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Model)
                .WithMany()
                .HasForeignKey(p => p.ModelId)
                .OnDelete(DeleteBehavior.SetNull); // Keep product if the phone model is deleted.

            // Product → CaseManufacturer
            modelBuilder.Entity<Product>()
                .HasOne(p => p.CaseManufacturer)
                .WithMany()
                .HasForeignKey(p => p.CaseManufacturerId)
                .OnDelete(DeleteBehavior.SetNull);

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PhoneModel>()
                .HasIndex(p => p.Name)
                .IsUnique();

            modelBuilder.Entity<CaseManufacturer>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(p => new { p.CaseName, p.CaseManufacturerId, p.ModelId })
                .IsUnique();

            modelBuilder.Entity<BankAccount>()
                .HasIndex(b => b.AccountName)
                .IsUnique();

            modelBuilder.Entity<ExpenseCategory>()
                .HasIndex(e => e.Name)
                .IsUnique();

            modelBuilder.Entity<CourierCompany>()
                .HasIndex(c => c.Name)
                .IsUnique();

            // ========== SEED DATA ==========

            // Seed BankAccounts (5 accounts)
            modelBuilder.Entity<BankAccount>().HasData(
                new BankAccount { BankAccountId = 1, AccountName = "HBL Main Account", AccountType = "Bank", CurrentBalance = 50000.00m, OpeningBalance = 50000.00m, OpeningDate = new DateTime(2024, 1, 1), IsActive = true },
                new BankAccount { BankAccountId = 2, AccountName = "JazzCash", AccountType = "Mobile", CurrentBalance = 10000.00m, OpeningBalance = 10000.00m, OpeningDate = new DateTime(2024, 1, 1), IsActive = true },
                new BankAccount { BankAccountId = 3, AccountName = "EasyPaisa", AccountType = "Mobile", CurrentBalance = 5000.00m, OpeningBalance = 5000.00m, OpeningDate = new DateTime(2024, 1, 1), IsActive = true },
                new BankAccount { BankAccountId = 4, AccountName = "Cash in Hand", AccountType = "Cash", CurrentBalance = 20000.00m, OpeningBalance = 20000.00m, OpeningDate = new DateTime(2024, 1, 1), IsActive = true },
                new BankAccount { BankAccountId = 5, AccountName = "Petty Cash", AccountType = "Cash", CurrentBalance = 5000.00m, OpeningBalance = 5000.00m, OpeningDate = new DateTime(2024, 1, 1), IsActive = true }
            );

            // Seed ExpenseCategories (8 categories)
            modelBuilder.Entity<ExpenseCategory>().HasData(
                new ExpenseCategory { CategoryId = 1, Name = "Rent", Description = "Office/shop rent" },
                new ExpenseCategory { CategoryId = 2, Name = "Utilities", Description = "Electricity, water, gas" },
                new ExpenseCategory { CategoryId = 3, Name = "Salaries", Description = "Employee salaries" },
                new ExpenseCategory { CategoryId = 4, Name = "Transport", Description = "Transportation costs" },
                new ExpenseCategory { CategoryId = 5, Name = "Packaging", Description = "Packaging materials" },
                new ExpenseCategory { CategoryId = 6, Name = "Marketing", Description = "Advertising and marketing" },
                new ExpenseCategory { CategoryId = 7, Name = "Office Supplies", Description = "Stationery and office items" },
                new ExpenseCategory { CategoryId = 8, Name = "Miscellaneous", Description = "Other expenses" }
            );

            // Seed CourierCompanies (5 companies)
            modelBuilder.Entity<CourierCompany>().HasData(
                new CourierCompany { CourierCompanyId = 1, Name = "TCS", ContactInfo = "111-123-456", IsActive = true },
                new CourierCompany { CourierCompanyId = 2, Name = "Leopards Courier", ContactInfo = "111-300-786", IsActive = true },
                new CourierCompany { CourierCompanyId = 3, Name = "M and P", ContactInfo = "042-111-202-202", IsActive = true },
                new CourierCompany { CourierCompanyId = 4, Name = "PostEx", ContactInfo = "042-111-767-839", IsActive = true },
                new CourierCompany { CourierCompanyId = 5, Name = "CallCourier", ContactInfo = "021-111-225-258", IsActive = true }
            );

            // Seed PhoneModels (8 iPhone models)
            modelBuilder.Entity<PhoneModel>().HasData(
                new PhoneModel { ModelId = 1, Name = "iPhone 16 Pro Max" },
                new PhoneModel { ModelId = 2, Name = "iPhone 16 Pro" },
                new PhoneModel { ModelId = 3, Name = "iPhone 16 Plus" },
                new PhoneModel { ModelId = 4, Name = "iPhone 16" },
                new PhoneModel { ModelId = 5, Name = "iPhone 15 Pro Max" },
                new PhoneModel { ModelId = 6, Name = "iPhone 15 Pro" },
                new PhoneModel { ModelId = 7, Name = "iPhone 15" },
                new PhoneModel { ModelId = 8, Name = "iPhone 14 Pro Max" }
            );

            // Seed CaseManufacturers (5 brands)
            modelBuilder.Entity<CaseManufacturer>().HasData(
                new CaseManufacturer { CaseManufacturerId = 1, Name = "Spigen" },
                new CaseManufacturer { CaseManufacturerId = 2, Name = "OtterBox" },
                new CaseManufacturer { CaseManufacturerId = 3, Name = "Casetify" },
                new CaseManufacturer { CaseManufacturerId = 4, Name = "UAG" },
                new CaseManufacturer { CaseManufacturerId = 5, Name = "ESR" }
            );

            // Seed Vendors (4 vendors with pre-calculated TotalCredit)
            modelBuilder.Entity<Vendor>().HasData(
                new Vendor { VendorId = 1, Name = "Mobile Hub Karachi", ContactInfo = "03001234567", TotalCredit = 42250.00m },
                new Vendor { VendorId = 2, Name = "Case World Lahore", ContactInfo = "03009876543", TotalCredit = 26000.00m },
                new Vendor { VendorId = 3, Name = "Tech Accessories", ContactInfo = "03215551234", TotalCredit = 27000.00m },
                new Vendor { VendorId = 4, Name = "Phone Parts Plus", ContactInfo = "03331112222", TotalCredit = 19750.00m }
            );

            // Seed Products (15 case + model combinations)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, CaseName = "Ultra Hybrid Clear", CaseManufacturerId = 1, ModelId = 1 },
                new Product { ProductId = 2, CaseName = "Ultra Hybrid Clear", CaseManufacturerId = 1, ModelId = 2 },
                new Product { ProductId = 3, CaseName = "Tough Armor", CaseManufacturerId = 1, ModelId = 5 },
                new Product { ProductId = 4, CaseName = "Defender Series", CaseManufacturerId = 2, ModelId = 1 },
                new Product { ProductId = 5, CaseName = "Defender Series", CaseManufacturerId = 2, ModelId = 3 },
                new Product { ProductId = 6, CaseName = "Commuter Series", CaseManufacturerId = 2, ModelId = 6 },
                new Product { ProductId = 7, CaseName = "Impact Crush", CaseManufacturerId = 3, ModelId = 1 },
                new Product { ProductId = 8, CaseName = "Impact Crush", CaseManufacturerId = 3, ModelId = 4 },
                new Product { ProductId = 9, CaseName = "Bounce Case", CaseManufacturerId = 3, ModelId = 7 },
                new Product { ProductId = 10, CaseName = "Monarch Pro", CaseManufacturerId = 4, ModelId = 1 },
                new Product { ProductId = 11, CaseName = "Monarch Pro", CaseManufacturerId = 4, ModelId = 2 },
                new Product { ProductId = 12, CaseName = "Plasma Series", CaseManufacturerId = 4, ModelId = 8 },
                new Product { ProductId = 13, CaseName = "Air Armor Clear", CaseManufacturerId = 5, ModelId = 1 },
                new Product { ProductId = 14, CaseName = "Air Armor Clear", CaseManufacturerId = 5, ModelId = 5 },
                new Product { ProductId = 15, CaseName = "Cloud Soft Case", CaseManufacturerId = 5, ModelId = 7 }
            );

            // Seed Purchases (20 purchases across 4 vendors)
            modelBuilder.Entity<Purchase>().HasData(
                // Vendor 1: Mobile Hub Karachi (5 purchases = 60,000 total)
                new Purchase { PurchaseId = 1, VendorId = 1, ProductId = 1, Quantity = 25, UnitPrice = 450.00m, PurchaseDate = new DateTime(2024, 12, 1) },
                new Purchase { PurchaseId = 2, VendorId = 1, ProductId = 4, Quantity = 15, UnitPrice = 850.00m, PurchaseDate = new DateTime(2024, 12, 3) },
                new Purchase { PurchaseId = 3, VendorId = 1, ProductId = 7, Quantity = 20, UnitPrice = 650.00m, PurchaseDate = new DateTime(2024, 12, 8) },
                new Purchase { PurchaseId = 4, VendorId = 1, ProductId = 10, Quantity = 10, UnitPrice = 1250.00m, PurchaseDate = new DateTime(2024, 12, 15) },
                new Purchase { PurchaseId = 5, VendorId = 1, ProductId = 13, Quantity = 30, UnitPrice = 350.00m, PurchaseDate = new DateTime(2024, 12, 20) },
                // Vendor 2: Case World Lahore (5 purchases = 48,250 total)
                new Purchase { PurchaseId = 6, VendorId = 2, ProductId = 2, Quantity = 20, UnitPrice = 450.00m, PurchaseDate = new DateTime(2024, 12, 2) },
                new Purchase { PurchaseId = 7, VendorId = 2, ProductId = 5, Quantity = 12, UnitPrice = 850.00m, PurchaseDate = new DateTime(2024, 12, 7) },
                new Purchase { PurchaseId = 8, VendorId = 2, ProductId = 8, Quantity = 25, UnitPrice = 550.00m, PurchaseDate = new DateTime(2024, 12, 12) },
                new Purchase { PurchaseId = 9, VendorId = 2, ProductId = 11, Quantity = 8, UnitPrice = 1200.00m, PurchaseDate = new DateTime(2024, 12, 18) },
                new Purchase { PurchaseId = 10, VendorId = 2, ProductId = 14, Quantity = 15, UnitPrice = 380.00m, PurchaseDate = new DateTime(2024, 12, 22) },
                // Vendor 3: Tech Accessories (5 purchases = 43,760 total)
                new Purchase { PurchaseId = 11, VendorId = 3, ProductId = 3, Quantity = 18, UnitPrice = 520.00m, PurchaseDate = new DateTime(2024, 12, 4) },
                new Purchase { PurchaseId = 12, VendorId = 3, ProductId = 6, Quantity = 10, UnitPrice = 780.00m, PurchaseDate = new DateTime(2024, 12, 10) },
                new Purchase { PurchaseId = 13, VendorId = 3, ProductId = 9, Quantity = 22, UnitPrice = 480.00m, PurchaseDate = new DateTime(2024, 12, 16) },
                new Purchase { PurchaseId = 14, VendorId = 3, ProductId = 12, Quantity = 6, UnitPrice = 1180.00m, PurchaseDate = new DateTime(2024, 12, 21) },
                new Purchase { PurchaseId = 15, VendorId = 3, ProductId = 15, Quantity = 28, UnitPrice = 320.00m, PurchaseDate = new DateTime(2024, 12, 28) },
                // Vendor 4: Phone Parts Plus (5 purchases = 35,200 total)
                new Purchase { PurchaseId = 16, VendorId = 4, ProductId = 1, Quantity = 12, UnitPrice = 450.00m, PurchaseDate = new DateTime(2024, 12, 5) },
                new Purchase { PurchaseId = 17, VendorId = 4, ProductId = 4, Quantity = 8, UnitPrice = 850.00m, PurchaseDate = new DateTime(2024, 12, 11) },
                new Purchase { PurchaseId = 18, VendorId = 4, ProductId = 7, Quantity = 15, UnitPrice = 650.00m, PurchaseDate = new DateTime(2024, 12, 17) },
                new Purchase { PurchaseId = 19, VendorId = 4, ProductId = 10, Quantity = 5, UnitPrice = 1250.00m, PurchaseDate = new DateTime(2024, 12, 23) },
                new Purchase { PurchaseId = 20, VendorId = 4, ProductId = 13, Quantity = 20, UnitPrice = 350.00m, PurchaseDate = new DateTime(2024, 12, 29) }
            );

            // Seed Payments (10 payments - dates after corresponding purchases, all from Cash in Hand)
            modelBuilder.Entity<Payment>().HasData(
                // Vendor 1: Mobile Hub Karachi (2 payments = 17,750)
                new Payment { PaymentId = 1, VendorId = 1, BankAccountId = 4, Amount = 8000.00m, PaymentDate = new DateTime(2024, 12, 10) },
                new Payment { PaymentId = 2, VendorId = 1, BankAccountId = 4, Amount = 9750.00m, PaymentDate = new DateTime(2024, 12, 25) },
                // Vendor 2: Case World Lahore (3 payments = 22,250)
                new Payment { PaymentId = 3, VendorId = 2, BankAccountId = 4, Amount = 7500.00m, PaymentDate = new DateTime(2024, 12, 14) },
                new Payment { PaymentId = 4, VendorId = 2, BankAccountId = 4, Amount = 9250.00m, PaymentDate = new DateTime(2024, 12, 28) },
                new Payment { PaymentId = 10, VendorId = 2, BankAccountId = 4, Amount = 5500.00m, PaymentDate = new DateTime(2025, 1, 5) },
                // Vendor 3: Tech Accessories (2 payments = 16,760)
                new Payment { PaymentId = 5, VendorId = 3, BankAccountId = 4, Amount = 6500.00m, PaymentDate = new DateTime(2024, 12, 18) },
                new Payment { PaymentId = 6, VendorId = 3, BankAccountId = 4, Amount = 10260.00m, PaymentDate = new DateTime(2024, 12, 30) },
                // Vendor 4: Phone Parts Plus (3 payments = 15,450)
                new Payment { PaymentId = 7, VendorId = 4, BankAccountId = 4, Amount = 5200.00m, PaymentDate = new DateTime(2024, 12, 19) },
                new Payment { PaymentId = 8, VendorId = 4, BankAccountId = 4, Amount = 6000.00m, PaymentDate = new DateTime(2024, 12, 26) },
                new Payment { PaymentId = 9, VendorId = 4, BankAccountId = 4, Amount = 4250.00m, PaymentDate = new DateTime(2025, 1, 2) }
            );

        }
    }
}
