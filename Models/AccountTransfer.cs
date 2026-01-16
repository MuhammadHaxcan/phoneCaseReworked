using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phoneCaseReworked.Models {
    public class AccountTransfer {
        [Key]
        public int TransferId { get; set; }

        [Required(ErrorMessage = "Source account is required.")]
        [ForeignKey("FromAccount")]
        public int FromAccountId { get; set; }

        public BankAccount? FromAccount { get; set; }

        [Required(ErrorMessage = "Destination account is required.")]
        [ForeignKey("ToAccount")]
        public int ToAccountId { get; set; }

        public BankAccount? ToAccount { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(1, 10000000, ErrorMessage = "Amount must be between 1 and 10,000,000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Transfer date is required.")]
        [Column(TypeName = "date")]
        public DateTime TransferDate { get; set; }

        [StringLength(50, ErrorMessage = "Reference cannot exceed 50 characters.")]
        public string? Reference { get; set; }

        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters.")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
