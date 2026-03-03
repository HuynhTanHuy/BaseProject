using MDM.BVCR.Core.Models.Equipments;

namespace MDM.BVCR.Core.Models.Lifecycles
{
    /// <summary>
    /// Kiểm tra bảo trì
    /// </summary>
    public class MaintenanceHitChecklist : AuditedEntity
    {
        /// <summary>
        /// Id Lượt bảo trì
        /// </summary>
        public Guid MaintenanceHitId { get; set; }
        public virtual MaintenanceHit MaintenanceHit { get; set; }

        /// <summary>
        /// Id Danh mục kiểm tra riêng thiết bị
        /// </summary>
        public Guid EquipmentChecklistId { get; set; }

        /// <summary>
        /// Danh mục kiểm tra riêng thiết bị
        /// </summary>
        public virtual EquipmentChecklist EquipmentChecklist { get; set; }

        /// <summary>
        /// Đã kiểm tra
        /// </summary>
        public bool IsChecked { get; set; }

        /// <summary>
        /// Được thông qua
        /// </summary>
        public bool IsPassed { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
