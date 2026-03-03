using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Utility.Constants;
using MDM.BVCR.Utility.Enums.Notification;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace MDM.BVCR.Services.Background.Workers.Equipments.Maintenances;

[DisallowConcurrentExecution]
public class EmergencyLevelWarningEquipmentMaintenanceJob(
    IRepository<Equipment> equipmentRepository,
    IRepository<EquipmentManagement> equipmentManagementRepository,
    IRepository<MaintenanceHit> maintenanceHitRepository,
    IRepository<PatientServiceEquipment> patientServiceEquipmentRepository,
    IRepository<Notification> notificationRepository,
    IRepository<Staff> staffRepository,
    IRepository<IdentityUserRole<Guid>> userRoleRepository,
    ISeenNotificationService seenNotificationService
) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var today = DateTime.Today;

        // Lấy tất cả thiết bị đang hoạt động
        var equipments = await equipmentRepository.QueryableAsNoTracking()
            .Where(e => !e.Delete && e.InServiceDate.HasValue)
            .ToListAsync();

        if (equipments.Count == 0) return;

        // Lấy MaintenanceHit mới nhất cho tất cả thiết bị batch
        var equipmentIds = equipments.Select(x => x.Id).ToList();

        var newestHits = await maintenanceHitRepository.QueryableAsNoTracking()
            .Where(h => equipmentIds.Contains(h.EquipmentId))
            .GroupBy(h => h.EquipmentId)
            .Select(g => g.OrderByDescending(x => x.StartDate).First())
            .ToListAsync();

        // Dictionary cho nhanh
        var newestHitDict = newestHits.ToDictionary(x => x.EquipmentId, x => x);

        // Lấy management cho toàn bộ thiết bị
        var managements = await equipmentManagementRepository.QueryableAsNoTracking()
    .Include(m => m.Management)
    .Where(m => !m.Delete && equipmentIds.Contains(m.EquipmentId) && m.IsUsing)
    .ToListAsync();

        var managementDict = managements
            .GroupBy(m => m.EquipmentId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(x => x.UpdateDate ?? x.CreateDate).First()
            );


        // Lấy role GroupLeader + Leader
        var groupLeaderRoleIds = await userRoleRepository.QueryableAsNoTracking()
            .Where(r => r.RoleId == new Guid(RoleConstants.GroupLeaderId))
            .Select(r => r.UserId)
            .ToListAsync();

        var leaderRoleIds = await userRoleRepository.QueryableAsNoTracking()
            .Where(r => r.RoleId == new Guid(RoleConstants.LeaderId))
            .Select(r => r.UserId)
            .ToListAsync();

        //  Lấy toàn bộ staff có userId
        var staffWithUser = await staffRepository.QueryableAsNoTracking()
            .Where(s => !s.Delete && s.UserId.HasValue)
            .ToListAsync();

        // Xử lý từng thiết bị
        foreach (var eq in equipments)
        {
            var hit = newestHitDict.GetValueOrDefault(eq.Id);

            var baseDate = hit?.StartDate ?? eq.InServiceDate.Value;
            var expectedDate = baseDate.AddMonths(eq.MaintenanceCycle).Date;

            var remainDays = (expectedDate - today).Days;

            if (remainDays <= 0 || remainDays > eq.EmergencyLevelWarningOnDate)
                continue;

            // lượt sử dụng từ lần maintenance gần nhất
            var usageCount = 0;

            if (hit != null)
            {
                usageCount = await patientServiceEquipmentRepository.QueryableAsNoTracking()
                    .Where(u => u.EquipmentId == eq.Id && u.CreateDate > hit.StartDate)
                    .CountAsync();
            }

            // Nội dung thông báo
            var content =
                "Đến kỳ bảo trì" +
                $"\nThiết bị: {eq.Code} - {eq.Name}" +
                $"\nThời gian dự kiến: {expectedDate:dd/MM/yyyy} - Còn lại: {remainDays} ngày" +
                $"\nĐịnh mức sử dụng: {usageCount}/{eq.MaintenanceCycleOnUsage}" +
                "\nMức độ: Khẩn cấp";

            // Check thông báo đã tồn tại trong ngày
            var existed = await notificationRepository.QueryableAsNoTracking()
                .AnyAsync(n =>
                    n.CreateDate.Date == today &&
                    n.Content == content
                );

            if (existed) continue;

            // Lấy management của thiết bị
            if (!managementDict.TryGetValue(eq.Id, out var mng))
                continue;

            var staffInGroup = staffWithUser
                .Where(s => s.GroupId == mng.GroupId)
                .Select(s => s.UserId!.Value)
                .ToList();

            var groupLeaders = staffInGroup.Intersect(groupLeaderRoleIds).ToList();

            var targetUserIds = new List<Guid>();
            targetUserIds.AddRange(leaderRoleIds);
            targetUserIds.AddRange(groupLeaders);

            if (mng.Management?.UserId != null)
                targetUserIds.Add(mng.Management.UserId.Value);

            targetUserIds = targetUserIds.Distinct().ToList();
            if (targetUserIds.Count == 0) continue;

            // Tạo thông báo
            var notification = await notificationRepository.AddAsync(new Notification
            {
                Content = content,
                Type = NotificationType.Type1,
                IsSent = true,
                CreateDate = DateTime.Now
            });

            await notificationRepository.SaveNowAsync();

            // SeenNotifications
            var seenList = targetUserIds.Select(uid => new PostSeenNotificationViewModel
            {
                NotificationId = notification.Id,
                UserId = uid,
                Content = content
            }).ToList();

            await seenNotificationService.AddMany(seenList);
        }
    }
}
