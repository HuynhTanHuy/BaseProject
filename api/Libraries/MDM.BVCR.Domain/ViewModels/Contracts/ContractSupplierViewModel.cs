namespace MDM.BVCR.Domain.ViewModels.Contracts
{
    public class ContractSupplierViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }
        public string ContractNo { get; set; }

        /// <summary>
        /// Id nhà cung cấp
        /// </summary>
        public Guid SupplierId { get; set; }
        public string SupplierTaxCode { get; set; }
        public string SupplierName { get; set; }

        /// <summary>
        /// Thứ tự
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// IsLead
        /// </summary>
        public bool IsLead { get; set; }
    }
}
