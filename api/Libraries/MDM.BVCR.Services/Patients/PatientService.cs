using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Notifications;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Notifications;
using MDM.BVCR.Domain.PostViewModels.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Services.Background.Jobs;
using MDM.BVCR.Services.Notifications.SeenNotifications;
using MDM.BVCR.Utility.Constants;
using MDM.BVCR.Utility.Enums.Notification;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MDM.BVCR.Services.Patients;

public class PatientService(
    IRepository<Patient> repository,
    IRepository<ServiceGroup> serviceGroupRepository,
    IRepository<PatientAssignedService> patientAssignedServiceRepository,
    IRepository<PatientServiceEquipment> patientServiceEquipmentRepository,
    IRepository<Equipment> equipmentRepository,
    IMapper mapper,
    IMDMBaseService currentUser,
    IBackgroundTaskQueue backgroundTaskQueue) : IPatientService
{
    public async Task<IQueryable<PatientViewModel>> GetAll()
    {
        var serviceGroups = await Task.Run(() => repository.QueryableAsNoTracking());

        return serviceGroups.ProjectTo<PatientViewModel>(mapper.ConfigurationProvider);
    }

    public async Task<IQueryable<PatientAssignedViewModel>> GetServices(DateTime ExecutionTime, string PatientCode)
    {
        var patientQuery = repository.QueryableAsNoTracking()
       .Include(x => x.Services).ThenInclude(x => x.Service).ThenInclude(x => x.ServiceGroup)
       .Include(x => x.Services).ThenInclude(x => x.Equipments).ThenInclude(x=>x.Equipment)
       .Where(x => x.PatientCode.Equals(PatientCode) || x.AdmissionCode.Equals(PatientCode));

        var patient = await patientQuery.FirstOrDefaultAsync();
        if (patient == null)
        {
            throw new Exception("Mã bệnh nhân không tồn tại trong hệ thống!");
        }

        var servicesForPatient = patient.Services
            .Where(x => !x.Delete && x.PatienId == patient.Id && x.ExecutionTime.Date.Equals(ExecutionTime.Date)).ToList();

        if (!servicesForPatient.Any())
        {
            throw new Exception("Không có dữ liệu phù hợp với ngày và bệnh nhân này.");
        }

        var result = new PatientAssignedViewModel
        {
            Id = patient.Id,
            TreatmentTime = servicesForPatient.First().TreatmentTime,
            PatienId = servicesForPatient.First().PatienId,
            RequestTime = servicesForPatient.First().RequestTime,
            ExecutionTime = servicesForPatient.First().ExecutionTime,
            PatientCode = patient.PatientCode,
            AdmissionCode = patient.AdmissionCode,
            PatientFullName = patient.PatientFullName,
            MedicalCode = patient.MedicalCode,
            Gender = patient.Gender,
            BirthYear = patient.BirthYear,
            HealthInsuranceNumber = patient.HealthInsuranceNumber,
            BedCode = patient.BedCode,
            PatientTypeId = patient.PatientTypeId,
            ServiceGroups = servicesForPatient
                .GroupBy(s => s.Service.ServiceGroupId)
                .Select(group => new ServiceGroupsViewModel
                {
                    Id = group.Key,
                    Code = group.FirstOrDefault().Service.ServiceGroup.Code,
                    Name = group.FirstOrDefault().Service.ServiceGroup.Name,
                    Services = group.Select(y => new ServiceDetailViewModel
                    {
                        Id = y.Id,
                        Code = y.Service.Code,
                        Name = y.Service.Name,
                        PriceTypeCode = y.PriceTypeCode,
                        PriceTypeName = y.PriceTypeName,
                        LocationCode = y.LocationCode,
                        LocationName = y.LocationName,
                        SurgeryTypeCode = y.SurgeryTypeCode,
                        SurgeryTypeName = y.SurgeryTypeName,
                        Quantity = y.Quantity,
                        UnitPrice = y.UnitPrice,
                        TotalAmount = y.TotalAmount,
                        UnitPriceHI = y.UnitPriceHI,
                        InsurancePaid = y.InsurancePaid,
                        PatientPaid = y.PatientPaid,
                        Equipments = y.Equipments.Where(x => x.PatientAssignedServiceId.Equals(y.Id))
                        .Select(x => new ServiceMapEquipmentViewModel
                        {
                            Id = x.Id,
                            PatientAssignedServiceId = x.PatientAssignedServiceId,
                            CreatorId = x.CreatorId,
                            CreateDate = x.CreateDate,
                            EquipmentId = x.EquipmentId,
                            EquipmentCode = x.Equipment.Code,
                            EquipmentName = x.Equipment.Name,

                        }).ToList()
                    }).ToList()
                }).ToList()
        };

        return new List<PatientAssignedViewModel> { result }.AsQueryable();
    }
    public async Task<IQueryable<PatientAssignedViewModel>> AddServices(PostPatientServiceViewModel model)
    {
        var patient = repository.QueryableAsNoTracking().FirstOrDefault(x => model.PatientId.Equals(x.Id));
        if (patient == null)
        {
            throw new Exception($"Id bệnh nhân {model.PatientId} không tồn tại trong hệ thống!");
        }

        foreach (var itemGroup in model.ServiceGroups)
        {
            var serviceGroup = serviceGroupRepository.QueryableAsNoTracking().Any(x => itemGroup.ServiceGroupId.Equals(x.Id));
            if (!serviceGroup)
            {
                throw new Exception($"Id nhóm dịch vụ {itemGroup.ServiceGroupId} không tồn tại trong hệ thống!");
            }

            foreach (var itemService in itemGroup.Services)
            {
                var service = await patientAssignedServiceRepository.Queryable()
                    .Include(x => x.Equipments)
                    .FirstOrDefaultAsync(x => x.Id.Equals(itemService.ServiceId) && x.ExecutionTime.Date.Equals(model.ExecutionTime.Date));

                if (service == null)
                {
                    throw new Exception($"Id dịch vụ {itemService.ServiceId} không tồn tại trong hệ thống!");
                }

                foreach (var itemEquipment in itemService.Equipments)
                {
                    var equipment = equipmentRepository.QueryableAsNoTracking().Any(x => itemEquipment.EquipmentId.Equals(x.Id));
                    if (!equipment)
                    {
                        throw new Exception($"Id thiết bị {itemEquipment.EquipmentId} không tồn tại trong hệ thống!");
                    }

                    var newData = new PatientServiceEquipment()
                    {
                        PatientAssignedServiceId= itemService.ServiceId,
                        EquipmentId = itemEquipment.EquipmentId,
                        CreatorId = currentUser.GetCurrentUserId(),
                        CreateDate = DateTime.Now
                    };
                    await patientServiceEquipmentRepository.AddAsync(newData);
                }

                try
                {
                    
                    await patientServiceEquipmentRepository.SaveNowAsync();
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    var entry = ex.Entries.Single();
                    var clientValues = (PatientAssignedService)entry.Entity;
                    var databaseEntry = entry.GetDatabaseValues();

                    if (databaseEntry == null)
                    {
                        throw new Exception("The entity you are trying to update no longer exists in the database.");
                    }
                    else
                    {
                        entry.OriginalValues.SetValues(databaseEntry);
                        // entry.CurrentValues.SetValues(databaseEntry);
                    }
                }
            }
        }

        await patientAssignedServiceRepository.SaveNowAsync();
        return await GetServices(model.ExecutionTime, patient.AdmissionCode);
    }

    public async Task<Patient> Add(PostPatientViewModel model)
    {
        var existPatientCode = repository.QueryableAsNoTracking().Any(x => model.PatientCode != null && x.PatientCode.ToLower() == model.PatientCode.ToLower());
        if (existPatientCode)
        {
            throw new Exception($"Mã bệnh nhân {model.PatientCode} đã tồn tại trong hệ thống!");
        }

        var existAdmissionCode = repository.QueryableAsNoTracking().Any(x => model.AdmissionCode != null && x.AdmissionCode.ToLower() == model.AdmissionCode.ToLower());
        if (existAdmissionCode)
        {
            throw new Exception($"Mã nhập viện {model.AdmissionCode} đã tồn tại trong hệ thống!");
        }

        var newData = mapper.Map<PostPatientViewModel, Patient>(model);
        foreach (var service in newData.Services) 
        {
            service.PatienId = newData.Id;
            foreach (var equipment in service.Equipments)
            {
                equipment.PatientAssignedServiceId = service.Id;
            }
        }

        await repository.AddAsync(newData);
        await repository.SaveNowAsync();

        var equipmentIds = model.Services.SelectMany(x => x.Equipments)
            .Select(x => x.EquipmentId).Distinct().ToList();

        foreach (var equipmentId in equipmentIds)
        {
            backgroundTaskQueue.QueueBackgroundWorkItem(async (serviceProvider, _) =>
            {
                await CheckEquipment(equipmentId, serviceProvider);
            } );
        }
            
        return newData;
    }

    private async Task CheckEquipment(Guid equipmentId, IServiceProvider serviceProvider)
    {
        var scope = serviceProvider.CreateScope();
        var equipmentRepository = scope.ServiceProvider.GetService<IRepository<Equipment>>();
        var equipmentManagementRepository = scope.ServiceProvider.GetService<IRepository<EquipmentManagement>>();
        var maintenanceHitRepository = scope.ServiceProvider.GetService<IRepository<MaintenanceHit>>();
        var patientServiceEquipmentRepository = scope.ServiceProvider.GetService<IRepository<PatientServiceEquipment>>();
        var notificationRepository = scope.ServiceProvider.GetService<IRepository<Notification>>();
        var staffRepository =  scope.ServiceProvider.GetService<IRepository<Staff>>();
        var userRoleRepository = scope.ServiceProvider.GetService<IRepository<IdentityUserRole<Guid>>>();
        var seenNotificationService = scope.ServiceProvider.GetService<ISeenNotificationService>();
            
        var equipment = await equipmentRepository.FindAsync(equipmentId);
            
        var newestMaintenanceHit = await maintenanceHitRepository.QueryableAsNoTracking()
            .Where(x => x.EquipmentId == equipmentId)
            .OrderByDescending(x => x.StartDate)
            .FirstOrDefaultAsync();
                
        var expectedDate = newestMaintenanceHit != null 
            ? newestMaintenanceHit.StartDate.AddMonths(equipment.MaintenanceCycle) 
            : equipment.InServiceDate.Value.AddMonths(equipment.MaintenanceCycle);
                
        var remainDays = (expectedDate.Date - DateTime.Today).Days;
        if (remainDays != equipment.MediumLevelWarningOnDate) return;
                
        var patientServiceEquipmentCount = await patientServiceEquipmentRepository.QueryableAsNoTracking()
            .Where(x => x.EquipmentId == equipment.Id && x.CreateDate > newestMaintenanceHit.StartDate)
            .CountAsync();

        var levelText = "";
        if (patientServiceEquipmentCount == equipment.LowLevelWarningOnUsage)
        {
            levelText = "Thấp";
        }
        else if (patientServiceEquipmentCount == equipment.MediumLevelWarningOnUsage)
        {
            levelText = "Trung bình";
        }
        else if (patientServiceEquipmentCount == equipment.EmergencyLevelWarningOnUsage || patientServiceEquipmentCount == equipment.MaintenanceCycleOnUsage)
        {
            levelText = "Khẩn cấp";
        }
            
        var content = "Đến kỳ bảo trì" +
                      $"\nThiết bị: {equipment.Code} - {equipment.Name}" +
                      $"\nThời gian dự kiến: {expectedDate:dd/MM/yyyy}  - Còn lại: {remainDays} ngày" +
                      $"\nĐịnh mức sử dụng: {patientServiceEquipmentCount}/{equipment.MaintenanceCycleOnUsage}" +
                      $"\nMức độ: {levelText}";
                
        var existed = await notificationRepository.QueryableAsNoTracking()
            .Where(x => x.CreateDate.Date == DateTime.Now.Date && x.Content == content)
            .FirstOrDefaultAsync();
                
        if (existed != null) return;
                
        var management = await equipmentManagementRepository.QueryableAsNoTracking()
            .Include(x => x.Management)
            .FirstOrDefaultAsync(x => !x.Delete && x.EquipmentId == equipment.Id && x.IsUsing);
                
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
        if (management?.Management.UserId != null) userIds.Add(management.Management.UserId.Value);
                
        userIds = userIds.Distinct().ToList();
        if (userIds.Count <= 0) return;
                
        var notification = await notificationRepository.AddAsync(new Notification
        {
            Content = content,
            Type = NotificationType.Type1,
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
    }
}