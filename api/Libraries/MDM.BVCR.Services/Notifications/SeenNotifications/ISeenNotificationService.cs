using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Domain.ViewModels.Notifications;

namespace MDM.BVCR.Services.Notifications.SeenNotifications;

public interface ISeenNotificationService
{
    Task<IQueryable<SeenNotificationViewModel>> GetAll();
    Task<SeenNotificationViewModel> Add(PostSeenNotificationViewModel model);
    Task<bool> AddMany(List<PostSeenNotificationViewModel> model);
    Task<bool> Seen(Guid id);
    Task<bool> Process(Guid id);
}