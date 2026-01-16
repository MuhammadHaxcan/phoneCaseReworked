using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class BankAccountViewModel
    {
        public List<BankAccount> Accounts { get; set; } = new();
        public BankAccount Account { get; set; } = new();
        public decimal TotalBalance { get; set; }
    }

    public class AccountLedgerViewModel
    {
        public BankAccount? Account { get; set; }
        public List<AccountLedgerEntryViewModel> Transactions { get; set; } = new();
        public List<BankAccount> Accounts { get; set; } = new();
        public int? SelectedAccountId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
    }

    public class AccountLedgerEntryViewModel
    {
        public DateTime Date { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
        public int EntityId { get; set; }  // For ordering within same date
        public int TypeOrder { get; set; } // 0=Opening, 1=Payment, 2=Expense, 3=COD, 4=Transfer
        public DateTime CreatedAt { get; set; } // For chronological ordering
    }

    public class AccountTransferViewModel
    {
        public List<BankAccount> Accounts { get; set; } = new();
        public AccountTransfer Transfer { get; set; } = new();
        public List<AccountTransfer> RecentTransfers { get; set; } = new();
    }
}
