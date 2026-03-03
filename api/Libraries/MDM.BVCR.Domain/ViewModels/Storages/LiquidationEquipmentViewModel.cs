namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class LiquidationEquipmentViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id thanh lý
        /// </summary>
        public Guid LiquidationId { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Mã thanh lý
        /// </summary>
        public string LiquidationCode { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }

        /// <summary>
        /// Giá báo giá
        /// </summary>
        public decimal QuotePrice { get; set; }

        /// <summary>
        /// Giá được chọn
        /// </summary>
        public decimal SelectedPrice { get; set; }

        /// <summary>
        /// Đã được bàn giao
        /// </summary>
        public bool IsHandedOver { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }

      
    }
}
