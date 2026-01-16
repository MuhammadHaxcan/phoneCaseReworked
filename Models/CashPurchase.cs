using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phoneCaseReworked.Models {
    public class CashPurchase {
        [Key]
        public int CashPurchaseId { get; set; }

        [Required(ErrorMessage = "Bank account is required.")]
        [ForeignKey("BankAccount")]
        public int BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(1, 1000000, ErrorMessage = "Amount must be between 1 and 1,000,000.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Purchase date is required.")]
        [Column(TypeName = "date")]
        public DateTime PurchaseDate { get; set; }

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; }

        [StringLength(50, ErrorMessage = "Reference cannot exceed 50 characters.")]
        public string? Reference { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
