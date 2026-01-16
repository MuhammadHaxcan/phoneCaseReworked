using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class VendorViewModel
    {
        public List<Vendor> Vendors { get; set; } = new();
        public Vendor NewVendor { get; set; } = new();
    }
}
