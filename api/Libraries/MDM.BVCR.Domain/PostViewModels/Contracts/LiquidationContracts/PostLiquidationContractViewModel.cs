namespace MDM.BVCR.Domain.PostViewModels.Contracts.LiquidationContracts
{
    public class PostLiquidationContractViewModel
    {
        /// <summary>
        /// Id tài trợ hợp đồng
        /// </summary>
        public Guid? Id { get; set; }

        // <summary>
        /// Id hợp đồng
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// Ngày lập chứng từ
        /// </summary>
        public DateTime DocumentDate { get; set; }

        /// <summary>
        /// Số tài khoản ngân hàng
        /// </summary>
        public string BankAccount { get; set; }

        /// <summary>
        /// Số chứng từ thanh lý
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// Tổng giá trị thanh lý
        /// </summary>
        public decimal TotalLiquidationAmount { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

        /// <summary>
        /// Danh sách chi tiết thanh lý hợp đồng
        /// </summary>
        public List<PostLiquidationContractDetailViewModel> Details { get; set; }
    }
}
