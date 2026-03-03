namespace MDM.BVCR.Domain.ViewModels.Storages
{
    /// <summary>
    /// Thiết bị kiểm kê
    /// </summary>
    public class InventoryEquipmentViewModel : ViewModelEntityId
    {
        public Guid InventoryScheduleId { get; set; }
        /// <summary>
        /// Id khoa kiểm kê
        /// </summary>
        public Guid InventoryDepartmentId { get; set; }
        public string DepartmentName { get; set; }

        /// <summary>
        /// Id thiết bị
        /// </summary>
        public Guid EquipmentId { get; set; }

        /// <summary>
        /// Tên thiết bị
        /// </summary>
        public string EquipmentName { get; set; }
        public string EquipmentCode { get; set; }
        
        public string EquipmentImage { get; set; }

        public List<InventoryEquipmentStatusViewModel> Statuses { get; set; } = [];
        public List<InventoryScheduleStaffViewModel> Staffs { get; set; } = [];
    }
}
