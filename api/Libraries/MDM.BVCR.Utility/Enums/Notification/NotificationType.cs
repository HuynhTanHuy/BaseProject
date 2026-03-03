using System.ComponentModel;

namespace MDM.BVCR.Utility.Enums.Notification;

/// <summary>
/// Loại thông báo
/// </summary>
public enum NotificationType
{
    [Description("Đến kì bảo trì")]
    Type1,
    [Description("Đến kì kiểm định")]
    Type2,
    [Description("Hết hạn hợp đồng")]
    Type3,
    [Description("Yêu cầu sửa chữa")]
    Type4,
    [Description("Thu hồi máy mượn")]
    Type5,
    [Description("Lịch kiểm kê")]
    Type6,
    [Description("Chuyển thiết bị ra ngoài")]
    Type7
}