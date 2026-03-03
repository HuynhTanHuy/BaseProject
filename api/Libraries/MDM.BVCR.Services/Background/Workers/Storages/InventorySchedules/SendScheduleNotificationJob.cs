using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using MDM.BVCR.Utility.Constants;
using MDM.BVCR.Utility.Enums.Notification;
using MDM.BVCR.Utility.Enums.Storages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;

namespace MDM.BVCR.Services.Background.Workers.Storages.InventorySchedules;

[DisallowConcurrentExecution]
public class SendScheduleNotificationJob(
    ILogger<SendScheduleNotificationJob> logger,
    IRepository<InventorySchedule> repository,
    IRepository<InventoryScheduleStaff> inventoryScheduleStaffRepository,
    IRepository<Notification> notificationRepository,
    IRepository<Staff> staffRepository,
    IRepository<IdentityUserRole<Guid>> userRoleRepository,
    ISeenNotificationService seenNotificationService) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var now = DateTime.Now;
        var schedules = await repository.QueryableAsNoTracking()
            .Include(x => x.Departments)
            .ThenInclude(x => x.Department)
            .Where(x => !x.Delete && x.NoticeDate.HasValue
                && EF.Functions.DateDiffSecond(x.NoticeDate.Value, now) >= -5
                && EF.Functions.DateDiffSecond(x.NoticeDate.Value, now) <= 5
                && x.Status == InventoryScheduleStatus.Aprroved)
            .ToListAsync();

        if (schedules.Count > 0)
        {
            foreach (var schedule in schedules)
            {
                foreach (var department in schedule.Departments)
                {
                    var content1 = "Lịch kiểm kê" + 
                                   $"\nPhòng TTBYT thông báo kế hoạch kiểm kê thiết bị y tế tại {department.Department.Name}" +
                                   $"\nĐợt kiểm kê: {schedule.Code} - {schedule.Name}" +
                                   $"\nThời gian dự kiến: {schedule.StartDate:dd/MM/yyyy HH:mm} - {schedule.EndDate:dd/MM/yyyy HH:mm}";
                    
                    var notification1 = new Notification
                    {
                        Content = content1,
                        Type = NotificationType.Type6,
                        IsSent = true,
                        CreateDate = DateTime.Now
                    };
                    
                    await notificationRepository.AddAsync(notification1);
                    
                    var departmentUserIds = await staffRepository.QueryableAsNoTracking()
                        .Where(x => !x.Delete && x.DepartmentId == department.DepartmentId && x.UserId.HasValue)
                        .Select(x => x.UserId.Value)
                        .ToListAsync();
                    
                    var inDepartmentRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
                        .Where(x => x.RoleId == new Guid(RoleConstants.DepartmentId))
                        .Select(x => x.UserId)
                        .ToListAsync();
                    
                    departmentUserIds = departmentUserIds.Intersect(inDepartmentRoleUserIds).ToList();

                    if (departmentUserIds.Count == 0) continue;

                    foreach (var departmentUserId in departmentUserIds)
                    {
                        logger.LogInformation("Notification job is started.");
                        try
                        {
                            await seenNotificationService.Add(new PostSeenNotificationViewModel
                            {
                                NotificationId = notification1.Id,
                                UserId = departmentUserId,
                                Content = content1
                            });

                            logger.LogInformation("Notification job completed successfully.");
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Error occurred while sending notification.");
                        }
                    }
                    
                    var content2 = "Lịch kiểm kê" + 
                                   "\nThông báo tham gia kiểm kê thiết bị y tế" +
                                   $"\nĐợt kiểm kê: {schedule.Code} - {schedule.Name}" +
                                   $"\nThời gian dự kiến: {schedule.StartDate:dd/MM/yyyy HH:mm} - {schedule.EndDate:dd/MM/yyyy HH:mm}";
                    
                    var notification2 = new Notification
                    {
                        Content = content2,
                        Type = NotificationType.Type6,
                        IsSent = true,
                        CreateDate = DateTime.Now
                    };
                    
                    await notificationRepository.AddAsync(notification2);
                    
                    var inventoryScheduleStaffUserIds = await inventoryScheduleStaffRepository.QueryableAsNoTracking()
                        .Include(x => x.Staff)
                        .Where(x => x.InventoryDepartmentId == department.Id && x.Staff.UserId.HasValue)
                        .Select(x => x.Staff.UserId.Value)
                        .ToListAsync();

                    var inEngineerOrGroupLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
                        .Where(x => x.RoleId == new Guid(RoleConstants.EngineerId) 
                                    || x.RoleId == new Guid(RoleConstants.GroupLeaderId))
                        .Select(x => x.UserId)
                        .ToListAsync();
                    
                    inventoryScheduleStaffUserIds = inventoryScheduleStaffUserIds.Intersect(inEngineerOrGroupLeaderRoleUserIds).ToList();
                    
                    var inAdministrativeOrLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
                        .Where(x => x.RoleId == new Guid(RoleConstants.LeaderId) 
                                    || x.RoleId == new Guid(RoleConstants.AdministrativeId))
                        .Select(x => x.UserId)
                        .ToListAsync();
                    
                    var userIds = inventoryScheduleStaffUserIds.Union(inAdministrativeOrLeaderRoleUserIds).ToList();
                    
                    if (userIds.Count == 0) continue;
                    
                    foreach (var userId in userIds)
                    {
                        logger.LogInformation("Notification job is started.");
                        try
                        {
                            await seenNotificationService.Add(new PostSeenNotificationViewModel
                            {
                                NotificationId = notification2.Id,
                                UserId = userId,
                                Content = content2
                            });

                            logger.LogInformation("Notification job completed successfully.");
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Error occurred while sending notification.");
                        }
                    }
                }

                schedule.Status = InventoryScheduleStatus.SentNotification;
                await repository.UpdateAsync(schedule);
            }
            
            await repository.SaveNowAsync();
        }        
    }
}