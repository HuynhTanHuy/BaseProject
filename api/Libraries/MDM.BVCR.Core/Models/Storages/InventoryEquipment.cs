using MDM.BVCR.Core.Models.Equipments;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Thiết bị kiểm kê
    /// </summary>
    public class InventoryEquipment : Entity
    {
        /// <summary>
        /// Id khoa kiểm kê
        /// </summary>
        public Guid InventoryDepartmentId { get; set; }

        /// <summary>
        /// Khoa kiểm kê
        /// </summary>
        public virtual InventoryDepartment InventoryDepartment { get; set; }
        
        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// thiết bị
        /// </summary>
        public virtual Equipment Equipment { get; set; }

        public virtual ICollection<InventoryEquipmentStatus> Statuses { get; set; }
    }
}
