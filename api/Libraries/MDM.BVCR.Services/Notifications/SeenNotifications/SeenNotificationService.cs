using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Domain.ViewModels.Notifications;
using MDM.BVCR.Services.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MDM.BVCR.Services.Notifications.SeenNotifications;

public class SeenNotificationService(
    ILogger<SeenNotificationService> logger,
    IHubContext<NotificationHub> notificationHub,
    IMapper mapper, 
    IRepository<SeenNotification> repository,
    IRepository<Notification> notificationRepository) : ISeenNotificationService
{
    public async Task<IQueryable<SeenNotificationViewModel>> GetAll()
    {
        var serviceGroups = await Task.Run(() => repository.QueryableAsNoTracking()
            .Include(x => x.Notification)
            .AsQueryable()
        );

        return serviceGroups.ProjectTo<SeenNotificationViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<SeenNotificationViewModel> Add(PostSeenNotificationViewModel model)
    {
        var entity = mapper.Map<PostSeenNotificationViewModel, SeenNotification>(model);
        var result = await repository.AddAsync(entity);

        await notificationHub.Clients.Group(model.UserId.ToString()).SendAsync(model.Content);
        await repository.SaveNowAsync();
        
        return mapper.Map<SeenNotification, SeenNotificationViewModel>(result);
    }

    public async Task<bool> AddMany(List<PostSeenNotificationViewModel> models)
    {
        var entities = mapper.Map<List<PostSeenNotificationViewModel>, List<SeenNotification>>(models);

        var userIds = entities.Select(x => x.UserId.ToString()).ToList();
        await notificationHub.Clients.Groups(userIds).SendAsync(models[0].Content);
        
        await repository.AddRangeAsync(entities);
        await repository.SaveNowAsync();
        
        return true;
    }

    public async Task<bool> Seen(Guid id)
    {
        try
        {
            var entity = await repository.FindAsync(id);
            if (entity == null) return false;
            
            entity.SeenDate = DateTime.Now;
            await repository.UpdateAsync(entity);
            await repository.SaveNowAsync();
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
        }
        
        return true;
    }
    
    public async Task<bool> Process(Guid id)
    {
        var entity = await repository.FindAsync(id);
        
        if (entity == null) return false;
        
        var notification = await notificationRepository.FindAsync(entity.NotificationId);
        notification.IsProcessed = true;
        await notificationRepository.UpdateAsync(notification);
        await notificationRepository.SaveNowAsync();

        return true;
    }
}