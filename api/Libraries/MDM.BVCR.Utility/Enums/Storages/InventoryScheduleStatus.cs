using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Storages
{
    /// <summary>
    /// Trạng thái lịch kiểm kê
    /// </summary>
    public enum InventoryScheduleStatus
    {
        [Description("Chờ phê duyệt")]
        Pending,
        [Description("Đã duyệt")]
        Aprroved,
        [Description("Không duyệt")]
        NotApproved,
        [Description("Đã gửi thông báo")]
        SentNotification,
        [Description("Chờ thực hiện")]
        WaitingForExecution,
        [Description("Đang thực hiện")]
        InProgress,
        [Description("Đã hoàn thành")]
        Completed
    }
}
