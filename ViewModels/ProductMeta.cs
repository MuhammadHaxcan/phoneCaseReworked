using phoneCaseReworked.Models;

namespace phoneCaseReworked.ViewModels
{
    public class ProductMetaViewModel
    {
        public List<CaseManufacturer> CaseManufacturers { get; set; } = new();
        public List<PhoneModel> PhoneModels { get; set; } = new();
    }
}
