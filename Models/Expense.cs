using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phoneCaseReworked.Models {
    public class Expense {
        [Key]
        public int ExpenseId { get; set; }

        [Required(ErrorMessage = "Bank account is required.")]
        [ForeignKey("BankAccount")]
        public int BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [ForeignKey("ExpenseCategory")]
        public int CategoryId { get; set; }

        public ExpenseCategory? ExpenseCategory { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(10, 1000000, ErrorMessage = "Amount must be between 10 and 1,000,000.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Expense date is required.")]
        [Column(TypeName = "date")]
        public DateTime ExpenseDate { get; set; }

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; }

        [StringLength(50, ErrorMessage = "Reference cannot exceed 50 characters.")]
        public string? Reference { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
