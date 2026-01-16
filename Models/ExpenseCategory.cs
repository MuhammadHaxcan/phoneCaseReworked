using System.ComponentModel.DataAnnotations;

namespace phoneCaseReworked.Models {
    public class ExpenseCategory {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(50, ErrorMessage = "Category name cannot exceed 50 characters.")]
        [MinLength(2, ErrorMessage = "Category name must be at least 2 characters.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters.")]
        public string? Description { get; set; }
    }
}
