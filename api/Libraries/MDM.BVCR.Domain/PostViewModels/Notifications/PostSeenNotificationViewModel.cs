namespace MDM.BVCR.Domain.PostViewModels.Notifications;

public class PostSeenNotificationViewModel
{
    /// <summary>
    /// Id thông báo
    /// </summary>
    public Guid NotificationId { get; set; }
    
    /// <summary>
    /// Id người xem
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// Nội dung thông báo
    /// </summary>
    public string Content { get; set; }
}