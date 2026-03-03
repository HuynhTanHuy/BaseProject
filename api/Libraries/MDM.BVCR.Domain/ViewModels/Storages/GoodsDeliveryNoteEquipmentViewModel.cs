using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    /// <summary>
    /// Thiết bị xuất kho
    /// </summary>
    public class GoodsDeliveryNoteEquipmentViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id phiếu xuất kho
        /// </summary>
        public Guid GoodsDeliveryNoteId { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }
        public string EquipmentCode { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }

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
