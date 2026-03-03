namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostGoodsReceivedNoteConsumableMaterialViewModel
    {
        /// <summary>
        /// Id vật tư tiêu hao
        /// </summary>
        public Guid ConsumableMaterialId { get; set; }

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
