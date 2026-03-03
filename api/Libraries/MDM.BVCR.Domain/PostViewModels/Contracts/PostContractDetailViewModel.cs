namespace MDM.BVCR.Domain.PostViewModels.Contracts
{
    public class PostContractDetailViewModel
    {
        public Guid? Id { get; set; }
        public Guid ContractId { get; set; }
        public Guid? BiddingPackageDetailId { get; set; }
        /// <summary>
        /// Thông số kỹ thuật
        /// </summary>
        public string TechnicalSpec { get; set; }

        /// <summary>
        /// Số lượng theo hợp đồng
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền sau VAT
        /// </summary>
        public decimal AmountAfterVAT { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
