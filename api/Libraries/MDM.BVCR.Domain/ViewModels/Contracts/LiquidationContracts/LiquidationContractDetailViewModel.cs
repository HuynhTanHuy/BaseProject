namespace MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts
{
    public class LiquidationContractDetailViewModel : ViewModelEntityNotDelete
    {
        /// <summary>
        /// Id thanh lý hợp đồng
        /// </summary>
        public Guid LiquidationContractId { get; set; }

        /// <summary>
        /// Id hạng mục hợp đồng
        /// </summary>
        public Guid ContractDetailId { get; set; }

        /// <summary>
        /// Số lượng thanh lý
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Đơn giá
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }
    }
}
