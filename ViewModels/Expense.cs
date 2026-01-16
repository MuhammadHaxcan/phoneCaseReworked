using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class ExpenseViewModel
    {
        public List<BankAccount> Accounts { get; set; } = new();
        public List<ExpenseCategory> Categories { get; set; } = new();
        public Expense Expense { get; set; } = new();
        public decimal? SelectedAccountBalance { get; set; }
    }

    public class ExpenseHistoryViewModel
    {
        public List<Expense> Expenses { get; set; } = new();
        public List<ExpenseCategory> Categories { get; set; } = new();
        public List<BankAccount> Accounts { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public int? SelectedAccountId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalExpenses { get; set; }
    }

    public class ExpenseCategoryViewModel
    {
        public List<ExpenseCategory> Categories { get; set; } = new();
        public ExpenseCategory Category { get; set; } = new();
    }

    public class ExpenseAnalyticsViewModel
    {
        public List<CategoryBreakdown> CategoryBreakdowns { get; set; } = new();
        public List<ExpenseCategory> Categories { get; set; } = new();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal ThisMonthTotal { get; set; }
        public decimal LastMonthTotal { get; set; }
        public string TopCategory { get; set; } = string.Empty;
    }

    public class CategoryBreakdown
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal ThisMonth { get; set; }
        public decimal LastMonth { get; set; }
        public decimal Total { get; set; }
        public decimal Percentage { get; set; }
    }
}
