namespace MDM.BVCR.Domain.ViewModels.Lifecycles
{
    public class MaintenanceHitChecklistViewModel : ViewModelEntity
    {
        /// <summary>
        /// Id Lượt bảo trì
        /// </summary>
        public Guid MaintenanceHitId { get; set; }

        /// <summary>
        /// Id Danh mục kiểm tra riêng thiết bị
        /// </summary>
        public Guid EquipmentChecklistId { get; set; }

        /// <summary>
        /// Mã danh mục
        /// </summary>
        public string ChecklistCode { get; set; }

        /// <summary>
        /// Danh mục kiểm tra riêng thiết bị
        /// </summary>
        public string EquipmentChecklistContent{ get; set; }

        /// <summary>
        /// Đã kiểm tra
        /// </summary>
        public bool IsChecked { get; set; }

        /// <summary>
        /// Được thông qua
        /// </summary>
        public bool IsPassed { get; set; }

        /// <summary>
        /// Tên danh mục 
        /// </summary>
        public string ChecklistName { get; set; }
        public string ChecklistNote { get; set; }

        /// <summary>
        /// Ghi chú
        /// </summary>
        public string Note { get; set; }
    }
}
