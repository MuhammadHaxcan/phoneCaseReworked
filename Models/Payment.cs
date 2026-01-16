using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phoneCaseReworked.Models {
    public class Payment {
        [Key]
        public int PaymentId { get; set; }

        [Required(ErrorMessage = "Vendor ID is required.")]
        [ForeignKey("Vendor")]
        public int VendorId { get; set; }

        public Vendor? Vendor { get; set; }

        [ForeignKey("BankAccount")]
        public int? BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(10, 100000, ErrorMessage = "Amount must be between 10 and 100000.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Payment date is required.")]
        [Column(TypeName = "date")]
        public DateTime PaymentDate { get; set; }

        [StringLength(50, ErrorMessage = "Reference cannot exceed 50 characters.")]
        public string? Reference { get; set; }

        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters.")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
