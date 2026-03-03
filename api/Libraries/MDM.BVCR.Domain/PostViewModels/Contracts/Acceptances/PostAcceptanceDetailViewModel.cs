namespace MDM.BVCR.Domain.PostViewModels.Contracts.Acceptances
{
    public class PostAcceptanceDetailViewModel
    {
        /// <summary>
        /// Id biên bản nghiệm thu
        /// </summary>
        public Guid AcceptanceId { get; set; }

        /// <summary>
        /// Id hạng mục hợp đồng
        /// </summary>
        public Guid ContractDetailId { get; set; }

        /// <summary>
        /// Số lượng nghiệm thu
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }
    }

    public class PostAcceptanceDetailToSaveViewModel
    {
        /// <summary>
        /// Id hạng mục hợp đồng
        /// </summary>
        public Guid ContractDetailId { get; set; }

        /// <summary>
        /// Số lượng nghiệm thu
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string? Note { get; set; }
    }
}
