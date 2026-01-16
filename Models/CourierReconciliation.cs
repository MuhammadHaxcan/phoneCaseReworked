using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phoneCaseReworked.Models {
    public class CourierReconciliation {
        [Key]
        public int ReconciliationId { get; set; }

        [Required(ErrorMessage = "Courier company is required.")]
        [ForeignKey("CourierCompany")]
        public int CourierCompanyId { get; set; }

        public CourierCompany? CourierCompany { get; set; }

        [Required(ErrorMessage = "Bank account is required.")]
        [ForeignKey("BankAccount")]
        public int BankAccountId { get; set; }

        public BankAccount? BankAccount { get; set; }

        [Required(ErrorMessage = "Total COD amount is required.")]
        [Range(0, 10000000, ErrorMessage = "Total COD amount must be between 0 and 10,000,000.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCODAmount { get; set; }

        [Required]
        [Range(0, 1000000, ErrorMessage = "Courier charges must be between 0 and 1,000,000.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal CourierCharges { get; set; } = 0.00m;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal NetAmount { get; set; } // TotalCODAmount - CourierCharges

        [Required(ErrorMessage = "Reconciliation date is required.")]
        [Column(TypeName = "date")]
        public DateTime ReconciliationDate { get; set; }

        [StringLength(50, ErrorMessage = "Reference cannot exceed 50 characters.")]
        public string? Reference { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
