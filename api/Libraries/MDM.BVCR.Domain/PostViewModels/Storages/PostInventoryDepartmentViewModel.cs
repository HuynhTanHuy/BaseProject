namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    /// <summary>
    /// Khoa kiểm kê
    /// </summary>
    public class PostInventoryDepartmentViewModel
    {
        /// <summary>
        /// Id lịch kiểm kê
        /// </summary>
        public Guid InventoryScheduleId { get; set; }

        /// <summary>
        /// Id Khoa phòng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Thời gian thực hiện
        /// </summary>
        public DateTime ExcuteDate { get; set; }

        /// <summary>
        /// Danh sách nhân viên kiểm kê
        /// </summary>
        public List<PostInventoryScheduleStaffViewModel> Staffs { get; set; } = [];

        /// <summary>
        /// Danh sách thiết bị kiểm kê
        /// </summary>
        public List<PostInventoryEquipmentViewModel> Equipments { get; set; } = [];
    }
}
