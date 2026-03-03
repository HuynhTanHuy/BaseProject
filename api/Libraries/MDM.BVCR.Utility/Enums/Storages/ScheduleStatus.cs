using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Storages;

/// <summary>
/// Trạng thái lịch
/// </summary>
public enum ScheduleStatus
{
    [Description("Chờ phê duyệt")]
    Pending,
    [Description("Đang duyệt")]
    Approved,
    [Description("Đã gửi thông báo")]
    NotificationSent,
    [Description("Chờ thực hiện")]
    WaitingForExecution,
    [Description("Đang thực hiện")]
    Processing,
    [Description("Hoàn thành")]
    Complete
}