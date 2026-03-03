using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    /// <summary>
    /// Tình trạng thiết bị kiểm kê
    /// </summary>
    public class PostInventoryEquipmentStatusViewModel
    {
        /// <summary>
        /// Id thiết bị kiểm kê
        /// </summary>
        public Guid InventoryEquipmentId { get; set; }

        /// <summary>
        /// Tình trạng thiết bị
        /// </summary>
        public EquipmentCondition? Condition { get; set; }

        /// <summary>
        /// Id Người kiểm kê
        /// </summary>
        public Guid StaffId { get; set; }

        /// <summary>
        /// Thời gian kiểm kê
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
