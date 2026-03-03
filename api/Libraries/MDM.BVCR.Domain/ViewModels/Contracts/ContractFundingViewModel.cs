namespace MDM.BVCR.Domain.ViewModels.Contracts
{
    public class ContractFundingViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Nguồn ngân sách
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }
        public string ContractNo { get; set; }

        public Guid FundingSourceId { get; set; }
        public string FundingSourceCode { get; set; }
        public string FundingSourceName { get; set; }

        /// <summary>
        /// Số lượng hợp đồng
        /// </summary>
        public decimal Amount { get; set; }
    }
}
