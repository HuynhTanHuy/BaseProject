namespace MDM.BVCR.Core.Models.Notifications;

/// <summary>
/// Xem thông báo
/// </summary>
public class SeenNotification : Entity
{
    /// <summary>
    /// Id thông báo
    /// </summary>
    public Guid NotificationId { get; set; }
    
    /// <summary>
    /// Thông báo
    /// </summary>
    public virtual Notification Notification { get; set; }
    
    /// <summary>
    /// Id người xem
    /// </summary>
    public Guid UserId { get; set; }
    
    /// <summary>
    /// Thời gian xem
    /// </summary>
    public DateTime? SeenDate { get; set; }
}