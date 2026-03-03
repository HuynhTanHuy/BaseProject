namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class GoodsReceivedNoteConsumableMaterialViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id phiếu nhập kho
        /// </summary>
        public Guid GoodsReceivedNoteId { get; set; }

        /// <summary>
        /// Id vật tư tiêu hao
        /// </summary>
        public Guid ConsumableMaterialId { get; set; }

        /// <summary>
        /// Vật tư tiêu hao
        /// </summary>
        public string ConsumableMaterialName { get; set; }
        public string ConsumableMaterialCode { get; set; }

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
