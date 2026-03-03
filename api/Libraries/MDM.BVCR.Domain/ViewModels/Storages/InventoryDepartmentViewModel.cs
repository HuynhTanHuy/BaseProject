namespace MDM.BVCR.Domain.ViewModels.Storages
{
    /// <summary>
    /// Khoa kiểm kê
    /// </summary>
    public class InventoryDepartmentViewModel : ViewModelEntity
    {
        /// <summary>
        /// Id lịch kiểm kê
        /// </summary>
        public Guid InventoryScheduleId { get; set; }

        /// <summary>
        /// Thời gian thực hiện
        /// </summary>
        public DateTime ExcuteDate { get; set; }

        /// <summary>
        /// Thời gian hoàn thành
        /// </summary>
        public DateTime? CompleteDate { get; set; }

        /// <summary>
        /// Thời gian khoa xác nhận
        /// </summary>
        public DateTime? DepartmentApproveDate { get; set; }

        /// <summary>
        /// Id Khoa phòng
        /// </summary>
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Khoa phòng
        /// </summary>
        public string DepartmentName { get; set; }

        /// <summary>
        /// Id Nhân viên khoa xác nhận
        /// </summary>
        public Guid? StaffId { get; set; }

        /// <summary>
        /// Nhân viên khoa xác nhận
        /// </summary>
        public string StaffName { get; set; }
        public int EquipmentCount { get; set; }
        public int StaffCount { get; set; }
        public List<InventoryScheduleStaffViewModel> Staffs { get; set; } = [];
    }
}
