namespace MDM.BVCR.Domain.ViewModels.Notifications;

public class SeenNotificationViewModel : ViewModelEntityId
{
    /// <summary>
    /// Thông báo
    /// </summary>
    public NotificationViewModel Notification { get; set; }
    
    /// <summary>
    /// Id người xem
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// Thời gian xem
    /// </summary>
    public DateTime? SeenDate { get; set; }
}