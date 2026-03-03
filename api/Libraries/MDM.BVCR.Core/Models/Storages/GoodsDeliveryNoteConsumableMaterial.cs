using MDM.BVCR.Core.Models.Equipments;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Vật tư tiêu hao xuất kho
    /// </summary>
    public class GoodsDeliveryNoteConsumableMaterial : Entity
    {
        /// <summary>
        /// Id phiếu xuất kho
        /// </summary>
        public Guid GoodsDeliveryNoteId { get; set; }

        /// <summary>
        /// Id vật tư tiêu hao
        /// </summary>
        public Guid ConsumableMaterialId { get; set; }

        /// <summary>
        /// Vật tư tiêu hao
        /// </summary>
        public virtual ConsumableMaterial ConsumableMaterial { get; set; }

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
