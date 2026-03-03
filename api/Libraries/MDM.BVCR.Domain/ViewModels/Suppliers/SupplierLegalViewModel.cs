using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Domain.ViewModels.Suppliers.SupplierLegals
{
    public class SupplierLegalViewModel : ViewModelEntityNotDelete
    {
        public string Code { get; set; }
        public string TaxCode { get; set; }
        public string SupplierName { get; set; }
    }
    public class SupplierLegalResultViewModel : ViewModelEntityNotDelete
    {
        public string Code { get; set; }
        public string TaxCode { get; set; }
        public string SupplierName { get; set; }
        public List<SupplierViewModel> Suppliers { get; set; }
    }
}
