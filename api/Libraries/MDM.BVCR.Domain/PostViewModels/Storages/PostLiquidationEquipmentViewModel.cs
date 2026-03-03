namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostLiquidationEquipmentViewModel
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Giá báo giá
        /// </summary>
        public decimal QuotePrice { get; set; }

        /// <summary>
        /// Giá được chọn
        /// </summary>
        public decimal SelectedPrice { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
