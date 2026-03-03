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

namespace MDM.BVCR.Services.Background.Workers.Lifecycles.RepairRequests;

[DisallowConcurrentExecution]
public class RemindMovingEquipmentInJob(
    IRepository<EquipmentMoving> repository,
    IRepository<RepairRequest> repairRequestRepository,
    IRepository<EquipmentManagement> equipmentManagementRepository,
    IRepository<Notification> notificationRepository,
    IRepository<Staff> staffRepository,
    IRepository<IdentityUserRole<Guid>> userRoleRepository,
    ISeenNotificationService seenNotificationService) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var equipmentMovings = await repository.QueryableAsNoTracking()
            .Include(x => x.RepairUnit.CurrentUnit)
            .Where(x => !x.Delete && x.AppointmentToMoveInDate.Value.Date == DateTime.Today && !x.IsRemindMovingIn)
            .ToListAsync();

        if (equipmentMovings.Count > 0)
        {
            foreach (var equipmentMoving in equipmentMovings)
            {
                var repairRequest = await repairRequestRepository.QueryableAsNoTracking()
                    .Include(x => x.Equipment)
                    .FirstOrDefaultAsync(x => !x.Delete && x.Id == equipmentMoving.RepairRequestId);
                
                if (repairRequest == null) continue;

                var creationStaff = await staffRepository.QueryableAsNoTracking()
                    .Include(x => x.Department)
                    .FirstOrDefaultAsync(x => x.Id == repairRequest.CreationStaffId);
                
                var engineerUserId = await staffRepository.QueryableAsNoTracking()
                    .Where(x => !x.Delete && x.Id == repairRequest.SurveyEngineerId)
                    .Select(x => x.UserId.Value)
                    .FirstOrDefaultAsync();
                
                var management = await equipmentManagementRepository.QueryableAsNoTracking()
                    .Include(x => x.Management)
                    .FirstOrDefaultAsync(x => !x.Delete && x.EquipmentId == repairRequest.EquipmentId && x.IsUsing);
                
                var groupStaffUserIds = await staffRepository.QueryableAsNoTracking()
                    .Where(x => !x.Delete && x.GroupId == management.GroupId && x.UserId.HasValue)
                    .Select(x => x.UserId.Value)
                    .ToListAsync();

                var inGroupLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
                    .Where(x => x.RoleId == new Guid(RoleConstants.GroupLeaderId))
                    .Select(x => x.UserId)
                    .ToListAsync();

                var groupLeaderUserIds = groupStaffUserIds.Intersect(inGroupLeaderRoleUserIds).ToList();
                
                var inLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
                    .Where(x => x.RoleId == new Guid(RoleConstants.LeaderId))
                    .Select(x => x.UserId)
                    .ToListAsync();
                
                var userIds = inLeaderRoleUserIds.Union(groupLeaderUserIds).ToList();
                userIds.Add(engineerUserId);
                userIds = userIds.Distinct().ToList();

                if (userIds.Count <= 0) continue;
                
                var content = "Chuyển thiết bị ra ngoài" +
                                  $"\nĐã đến thời gian hẹn chuyển vào: {equipmentMoving.AppointmentToMoveInDate:dd/MM/yyyy}" +
                                  $"\nĐơn vị hẹn: {equipmentMoving.RepairUnit.CurrentUnit.Name}"+
                                  $"\nThiết bị: {repairRequest.Equipment.Code} - {repairRequest.Equipment.Name}" +
                                  $"\nKhoa: {creationStaff.Department.Name}";
                    
                var notification = await notificationRepository.AddAsync(new Notification
                {
                    Content = content,
                    Type = NotificationType.Type7,
                    IsSent = true,
                    CreateDate = DateTime.Now
                });
            
                var seenNotifications = userIds.Select(x => new PostSeenNotificationViewModel
                {
                    NotificationId = notification.Id,
                    UserId = x,
                    Content = content
                }).ToList();

                await seenNotificationService.AddMany(seenNotifications);
                
                equipmentMoving.IsRemindMovingIn = true;
                await repository.UpdateAsync(equipmentMoving);
                await repository.SaveNowAsync();
            }
        }
    }
}