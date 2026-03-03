namespace MDM.BVCR.Domain.PostViewModels.Contracts
{
    public class PostContractSupplierViewModel
    {
        public Guid? Id { get; set; }
        public Guid ContractId { get; set; }
        public Guid SupplierId { get; set; }

        public int Order { get; set; }
        public bool IsLead { get; set; }
    }
}
