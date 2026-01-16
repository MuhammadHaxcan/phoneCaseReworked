using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class ProductViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<PhoneModel> PhoneModels { get; set; } = new();
        public List<CaseManufacturer> CaseManufacturers { get; set; } = new();
        public Product Product { get; set; } = new Product();
    }
}
