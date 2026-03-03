using MDM.BVCR.Utility.Enums.Notification;

namespace MDM.BVCR.Domain.ViewModels.Notifications;

public class NotificationViewModel : ViewModelEntityId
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
    public DateTime SentDate { get; set; }
}