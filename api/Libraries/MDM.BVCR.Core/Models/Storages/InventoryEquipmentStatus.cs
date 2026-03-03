using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Utility.Enums.Equipments;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Tình trạng thiết bị kiểm kê
    /// </summary>
    public class InventoryEquipmentStatus : Entity
    {
        /// <summary>
        /// Id thiết bị kiểm kê
        /// </summary>
        public Guid InventoryEquipmentId { get; set; }

        /// <summary>
        /// Thiết bị kiểm kê
        /// </summary>
        public virtual InventoryEquipment InventoryEquipment { get; set; }
        
        /// <summary>
        /// Tình trạng thiết bị
        /// </summary>
        public EquipmentCondition Condition { get; set; }

        /// <summary>
        /// Id Người kiểm kê
        /// </summary>
        public Guid StaffId { get; set; }

        /// <summary>
        /// Người kiểm kê
        /// </summary>
        public virtual Staff Staff { get; set; }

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
