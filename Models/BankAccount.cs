using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phoneCaseReworked.Models {
    public class BankAccount {
        [Key]
        public int BankAccountId { get; set; }

        [Required(ErrorMessage = "Account name is required.")]
        [StringLength(50, ErrorMessage = "Account name cannot exceed 50 characters.")]
        [MinLength(3, ErrorMessage = "Account name must be at least 3 characters.")]
        public string AccountName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Account type is required.")]
        [StringLength(20)]
        public string AccountType { get; set; } = string.Empty; // Bank, Mobile, Cash

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentBalance { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OpeningBalance { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "date")]
        public DateTime OpeningDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
