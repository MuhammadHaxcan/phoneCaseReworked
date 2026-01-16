using System.ComponentModel.DataAnnotations;

namespace phoneCaseReworked.Models {
    public class CourierCompany {
        [Key]
        public int CourierCompanyId { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(50, ErrorMessage = "Company name cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = "Company name must be at least 2 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Contact info cannot exceed 50 characters.")]
        public string? ContactInfo { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
