using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Domain.ViewModels.Storages
{
    /// <summary>
    /// Lịch kiểm kê
    /// </summary>
    public class InventoryScheduleViewModel : ViewModelEntityUser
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
        public string LeaderName { get; set; }

        /// <summary>
        /// Trạng thái
        /// </summary>
        public InventoryScheduleStatus Status { get; set; }
    }
}
