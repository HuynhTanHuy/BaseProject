namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class GoodsDeliveryNoteConsumableMaterialViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id phiếu xuất kho
        /// </summary>
        public Guid GoodsReceivedNoteId { get; set; }

        /// <summary>
        /// Id vật tư tiêu hao
        /// </summary>
        public Guid ConsumableMaterialId { get; set; }
        public string ConsumableMaterialCode { get; set; }

        /// <summary>
        /// Vật tư tiêu hao
        /// </summary>
        public string ConsumableMaterialName { get; set; }

        /// <summary>
        /// Số lượng vật tư tiêu hao
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Đã được bàn giao
        /// </summary>
        public bool IsHandedOver { get; set; }
    }
}
