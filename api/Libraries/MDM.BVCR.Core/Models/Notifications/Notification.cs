using MDM.BVCR.Utility.Enums.Notification;

namespace MDM.BVCR.Core.Models.Notifications;

/// <summary>
/// Thông báo
/// </summary>
public class Notification : Entity
{
    /// <summary>
    /// Nội dung
    /// </summary>
    public string Content { get; set; }
    
    /// <summary>
    /// Loại thông báo
    /// </summary>
    public NotificationType Type { get; set; }
    
    /// <summary>
    /// Đã gửi
    /// </summary>
    public bool IsSent { get; set; }
    
    /// <summary>
    /// Đã xử lý
    /// </summary>
    public bool IsProcessed { get; set; }
    
    /// <summary>
    /// Ngày tạo
    /// </summary>
    public DateTime CreateDate { get; set; }
}