using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Core.Models.Storages
{
    /// <summary>
    /// Lịch kiểm kê
    /// </summary>
    public class InventorySchedule : AuditedEntityUser
    {
        /// <summary>
        /// Mã
        /// </summary>
        public string Code { get; set; }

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

        /// <summary>
        /// Thời gian gửi thông báo
        /// </summary>
        public DateTime? NoticeDate { get; set; }

        /// <summary>
        /// Thời gian duyệt
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        /// <summary>
        /// Id Lãnh đạo duyệt
        /// </summary>
        public Guid? LeaderId { get; set; }

        /// <summary>
        /// Lãnh đạo duyệt
        /// </summary>
        public virtual Staff Leader { get; set; }

        /// <summary>
        /// Khoa kiểm kê
        /// </summary>
        public virtual ICollection<InventoryDepartment> Departments { get; set; }

        /// <summary>
        /// Trạng thái lịch kiểm kê
        /// </summary>
        public InventoryScheduleStatus Status { get; set; } 

        public InventorySchedule()
        {
            Departments = [];
        }
    }
}
