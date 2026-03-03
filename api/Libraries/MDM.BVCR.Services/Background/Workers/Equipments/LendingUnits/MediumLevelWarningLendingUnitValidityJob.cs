using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using MDM.BVCR.Utility.Constants;
using MDM.BVCR.Utility.Enums.Notification;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace MDM.BVCR.Services.Background.Workers.Equipments.LendingUnits;

[DisallowConcurrentExecution]
public class MediumLevelWarningLendingUnitValidityJob(
    IRepository<LendingUnit> repository,
    IRepository<EquipmentManagement> equipmentManagementRepository,
    IRepository<Notification> notificationRepository,
    IRepository<Staff> staffRepository,
    IRepository<IdentityUserRole<Guid>> userRoleRepository,
    ISeenNotificationService seenNotificationService) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var today = DateTime.Now.Date;

        var lendingUnits = await repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.Supplier)
            .Where(x => !x.Delete && x.IsValidity && !x.IsSentMediumLevelWarning)
            .ToListAsync();

        if (!lendingUnits.Any()) return;

        // Load role users 1 lần
        var groupLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
            .Where(x => x.RoleId == new Guid(RoleConstants.GroupLeaderId))
            .Select(x => x.UserId)
            .ToListAsync();

        var adminAndLeaderRoleUserIds = await userRoleRepository.QueryableAsNoTracking()
            .Where(x =>
                x.RoleId == new Guid(RoleConstants.LeaderId) ||
                x.RoleId == new Guid(RoleConstants.AdministrativeId))
            .Select(x => x.UserId)
            .ToListAsync();

        foreach (var lendingUnit in lendingUnits)
        {
            var remainDays = (lendingUnit.To.Date - today).Days + 1;

            if (remainDays != lendingUnit.Equipment.MediumLevelWarningOnDate)
                continue;

            lendingUnit.IsSentMediumLevelWarning = true;

            var content =
                "Thu hồi máy mượn" +
                $"\nHợp đồng mượn thiết bị số: {lendingUnit.Number} - Hiệu lực {lendingUnit.From:dd/MM/yyyy} - {lendingUnit.To:dd/MM/yyyy} - Còn lại: {remainDays} ngày" +
                $"\nĐơn vị: {lendingUnit.Supplier.Name}" +
                $"\nThiết bị: {lendingUnit.Equipment.Code} - {lendingUnit.Equipment.Name}" +
                "\nMức độ: Trung bình";

            // Chống trùng thông báo trong ngày
            var existed = await notificationRepository.QueryableAsNoTracking()
                .AnyAsync(x => x.CreateDate.Date == today && x.Content == content);

            if (existed) continue;

            var management = await equipmentManagementRepository.QueryableAsNoTracking()
                .Include(x => x.Management)
                .FirstOrDefaultAsync(x =>
                    !x.Delete &&
                    x.EquipmentId == lendingUnit.EquipmentId &&
                    x.IsUsing);

            if (management == null) continue;

            var groupStaffUserIds = await staffRepository.QueryableAsNoTracking()
                .Where(x =>
                    !x.Delete &&
                    x.GroupId == management.GroupId &&
                    x.UserId.HasValue)
                .Select(x => x.UserId!.Value)
                .ToListAsync();

            var groupLeaderUserIds = groupStaffUserIds
                .Intersect(groupLeaderRoleUserIds)
                .ToList();

            var userIds = adminAndLeaderRoleUserIds
                .Union(groupLeaderUserIds)
                .ToList();

            if (management.Management?.UserId != null)
                userIds.Add(management.Management.UserId.Value);

            userIds = userIds.Distinct().ToList();
            if (!userIds.Any()) continue;

            var notification = await notificationRepository.AddAsync(new Notification
            {
                Content = content,
                Type = NotificationType.Type5,
                IsSent = true,
                CreateDate = DateTime.Now
            });

            await notificationRepository.SaveNowAsync();

            var seenNotifications = userIds.Select(userId => new PostSeenNotificationViewModel
            {
                NotificationId = notification.Id,
                UserId = userId,
                Content = content
            }).ToList();

            await seenNotificationService.AddMany(seenNotifications);

            await repository.UpdateAsync(lendingUnit);
            await repository.SaveNowAsync();
        }
    }
}