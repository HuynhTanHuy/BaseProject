using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    public class PostGoodsReceivedNoteEquipmentViewModel
    {
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Tình trạng thiết bị
        /// </summary>
        public EquipmentCondition? Condition { get; set; }

        /// <summary>
        /// Đã bàn giao
        /// </summary>
        public bool IsHandedOver { get; set; }
    }
}
