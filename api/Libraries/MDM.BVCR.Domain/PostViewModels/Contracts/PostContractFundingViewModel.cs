namespace MDM.BVCR.Domain.PostViewModels.Contracts
{
    public class PostContractFundingViewModel
    {
        public Guid? Id { get; set; }
        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }

        public Guid FundingSourceId { get; set; }

        /// <summary>
        /// Số lượng
        /// </summary>
        public decimal Amount { get; set; }        

    }
}
