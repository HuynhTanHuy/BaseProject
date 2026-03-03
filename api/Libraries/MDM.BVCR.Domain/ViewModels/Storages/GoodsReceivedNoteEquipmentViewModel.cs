using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    public class GoodsReceivedNoteEquipmentViewModel : ViewModelEntityId
    {
        /// <summary>
        /// Id phiếu xuất kho
        /// </summary>
        public Guid GoodsReceivedNoteId { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }
        public string EquipmentCode { get; set; }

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
