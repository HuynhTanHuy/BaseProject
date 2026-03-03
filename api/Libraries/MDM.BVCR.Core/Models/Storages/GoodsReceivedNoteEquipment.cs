using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Thiết bị nhập kho
    /// </summary>
    public class GoodsReceivedNoteEquipment : Entity
    {
        /// <summary>
        /// Id phiếu nhập kho
        /// </summary>
        public Guid GoodsReceivedNoteId { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Thiết bị
        /// </summary>
        public virtual Equipment Equipment { get; set; }

        /// <summary>
        /// Tình trạng thiết bị
        /// </summary>
        public EquipmentCondition? Condition { get; set; }

        /// <summary>
        /// Đã được bàn giao
        /// </summary>
        public bool IsHandedOver { get; set; }
    }
}
