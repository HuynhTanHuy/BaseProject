namespace MDM.BVCR.Domain.ViewModels.Suppliers
{
    public class PlaceViewModel : ViewModelEntityId
    {
        public string ProvinceCodeBNV { get; set; }
        public string ProvinceCodeTMS { get; set; }
        public string ProvinceName { get; set; }
        public List<WardViewModel> Wards { get; set; } = new List<WardViewModel>();
    }
    public class WardViewModel : ViewModelEntityId
    {
        public string WardCode { get; set; }
        public string WardName { get; set; }
    }
}
