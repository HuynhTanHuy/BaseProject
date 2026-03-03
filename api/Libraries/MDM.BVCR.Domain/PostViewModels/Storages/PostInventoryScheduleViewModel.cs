using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Domain.PostViewModels.Storages
{
    /// <summary>
    /// Lịch kiểm kê
    /// </summary>
    public class PostInventoryScheduleViewModel
    {
        /// <summary>
        /// Tên
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Thời gian bắt đầu
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Thời gian kết thúc
        /// </summary>
        public DateTime EndDate { get; set; }
        public DateTime NoticeDate { get; set; }
        public List<PostInventoryScheduleDepartmentViewModel> Departments { get; set; } = [];
    }
    public class PostInventoryScheduleDepartmentViewModel
    {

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

    public class ApproveInventoryScheduleViewModel
    {
        /// <summary>
        /// Id Lãnh đạo duyệt
        /// </summary>
        public Guid LeaderId { get; set; }

        /// <summary>
        /// Thời gian duyệt
        /// </summary>
        public DateTime ApprovalDate { get; set; }

        /// <summary>
        /// Trạng thái (Đã duyệt hoặc Không duyệt)
        /// </summary>
        public InventoryScheduleStatus Status { get; set; }
    }
}
