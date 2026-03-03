using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using MDM.BVCR.Utility.Constants;
using MDM.BVCR.Utility.Enums.Notification;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace MDM.BVCR.Services.Background.Workers.Lifecycles.MaintenanceUnits;

[DisallowConcurrentExecution]
public class EmergencyLevelWarningMaintenanceUnitValidityJob(
    IRepository<MaintenanceUnit> repository,
    IRepository<EquipmentManagement> equipmentManagementRepository,
    IRepository<Notification> notificationRepository,
    IRepository<Staff> staffRepository,
    IRepository<IdentityUserRole<Guid>> userRoleRepository,
    ISeenNotificationService seenNotificationService) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var maintenanceUnits = await repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.CurrentUnit)
            .Where(x => !x.Delete && x.IsValidity && x.SentEmergencyLevelCount < x.Equipment.EmergencyLevelWarningOnDate)
            .ToListAsync();
        
        if (maintenanceUnits.Count > 0)
        {
            foreach (var maintenanceUnit in maintenanceUnits)
            {
                var remainDays = (maintenanceUnit.To.Date - DateTime.Now.Date).Days + 1;
                if (remainDays <= maintenanceUnit.Equipment.EmergencyLevelWarningOnDate && remainDays > 0)
                {
                    maintenanceUnit.SentEmergencyLevelCount += 1;
                }
                else {
                    continue;
                }
                
                var content = "Hết hạn hợp đồng" +
                              $"\nHợp đồng bảo trì số: {maintenanceUnit.Number} - Hiệu lực {maintenanceUnit.From:dd/MM/yyyy} - {maintenanceUnit.To:dd/MM/yyyy}  - Còn lại: {remainDays} ngày" +
                              $"\nĐơn vị: {maintenanceUnit.CurrentUnit.Name}" +
                              $"\nThiết bị: {maintenanceUnit.Equipment.Code} - {maintenanceUnit.Equipment.Name}" +
                              "\nMức độ: Khẩn cấp";
        
                var existed = await notificationRepository.QueryableAsNoTracking()
                    .Where(x => x.CreateDate.Date == DateTime.Now.Date && x.Content == content)
                    .FirstOrDefaultAsync();
                
                if (existed != null) continue;
                
                var management = await equipmentManagementRepository.QueryableAsNoTracking()
                    .Include(x => x.Management)
                    .FirstOrDefaultAsync(x => !x.Delete && x.EquipmentId == maintenanceUnit.EquipmentId && x.IsUsing);
                
                var groupStaffUserIds = await staffRepository.QueryableAsNoTracking()
                    .Where(x => !x.Delete && x.GroupId == management.GroupId && x.UserId.HasValue)
                    .Select(x => x.UserId.Value)
                    .ToListAsync();
        
                var inGroupLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
                    .Where(x => x.RoleId == new Guid(RoleConstants.GroupLeaderId))
                    .Select(x => x.UserId)
                    .ToListAsync();
        
                var groupLeaderUserIds = groupStaffUserIds.Intersect(inGroupLeaderRoleUserIds).ToList();
                
                var inAdministrativeAndLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
                    .Where(x => x.RoleId == new Guid(RoleConstants.LeaderId) || x.RoleId == new Guid(RoleConstants.AdministrativeId))
                    .Select(x => x.UserId)
                    .ToListAsync();
                
                var userIds = inAdministrativeAndLeaderRoleUserIds.Union(groupLeaderUserIds).ToList();
                if (management?.Management.UserId != null) userIds.Add(management.Management.UserId.Value);
                
                userIds = userIds.Distinct().ToList();
                if (userIds.Count <= 0) continue;
                
                var notification = await notificationRepository.AddAsync(new Notification
                {
                    Content = content,
                    Type = NotificationType.Type3,
                    IsSent = true,
                    CreateDate = DateTime.Now
                });
                await notificationRepository.SaveNowAsync();
            
                var seenNotifications = userIds.Select(x => new PostSeenNotificationViewModel
                {
                    NotificationId = notification.Id,
                    UserId = x,
                    Content = content
                }).ToList();
        
                await seenNotificationService.AddMany(seenNotifications);
                
                await repository.UpdateAsync(maintenanceUnit);
                await repository.SaveNowAsync();
            }
        }
    }
}