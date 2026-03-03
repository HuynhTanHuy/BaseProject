using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Core.Repositories;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Storages.InventoryEquipments;

public class InventoryEquipmentService(
    IMapper mapper,
    IRepository<InventoryEquipment> repository,
    IRepository<InventoryEquipmentStatus> statusRepository,
    IRepository<Equipment> equipmentRepository)
    : IInventoryEquipmentService
{
    public async Task<IQueryable<InventoryEquipmentViewModel>> GetAll()
    {
        var inventoryEquipments = await Task.Run(() => repository.QueryableAsNoTracking()
        .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(x => x.UploadFile)
        .Include(x => x.InventoryDepartment).ThenInclude(x => x.Staffs).ThenInclude(y => y.Staff)
        .Include(x => x.InventoryDepartment).ThenInclude(x => x.Department)
        .Include(x => x.Statuses)
        .ToListAsync()); 

        var inventoryEquipmentsViewModel = mapper.Map<List<InventoryEquipmentViewModel>>(inventoryEquipments);

        return inventoryEquipmentsViewModel.AsQueryable();
    }

    public async Task<List<InventoryEquipmentViewModel>> Check(List<PostInventoryEquipmentStatusViewModel> models)
    {
        var inventoryEquipmentIds = models.Select(m => m.InventoryEquipmentId).Distinct().ToList();
        var staffIds = models.Select(m => m.StaffId).Distinct().ToList();

        var inventoryEquipments = await repository.QueryableAsNoTracking()
            .Include(x => x.Equipment)
            .Include(x => x.InventoryDepartment).ThenInclude(x => x.Staffs).ThenInclude(y => y.Staff)
            .Include(x => x.Statuses)
            .Where(x => inventoryEquipmentIds.Contains(x.Id)).ToListAsync();

        if(inventoryEquipments==null)
        {
            throw new Exception($"Danh sách thiết bị kiểm kê đã tồn tại trong hệ thống!");
        }

        var existingStatuses = await statusRepository.QueryableAsNoTracking()
            .Where(x => inventoryEquipmentIds.Contains(x.InventoryEquipmentId) && staffIds.Contains(x.StaffId))
            .ToListAsync();

        var statusesToUpdate = new List<InventoryEquipmentStatus>();
        foreach (var model in models)
        {
            if (model.Condition == null)
            {
                continue;
            }

            var inventoryEquipment = inventoryEquipments.FirstOrDefault(x => x.Id == model.InventoryEquipmentId);
            if (inventoryEquipment != null)
            {
                var duplicateStatus = existingStatuses.FirstOrDefault(x => x.InventoryEquipmentId == model.InventoryEquipmentId && x.StaffId == model.StaffId);

                if (duplicateStatus != null)
                {
                    duplicateStatus = mapper.Map(model, duplicateStatus);
                    statusesToUpdate.Add(duplicateStatus);
                }
                else
                {
                    var newStatus = mapper.Map<PostInventoryEquipmentStatusViewModel, InventoryEquipmentStatus>(model);
                    newStatus.InventoryEquipmentId = model.InventoryEquipmentId;
                    statusesToUpdate.Add(newStatus);
                }
            }
        }

        if (statusesToUpdate.Any())
        {
            await statusRepository.UpdateRangeAsync(statusesToUpdate.Where(x => existingStatuses.Contains(x)).ToList());
            await statusRepository.AddRangeAsync(statusesToUpdate.Where(x => !existingStatuses.Contains(x)).ToList());
            await statusRepository.SaveNowAsync();
        }

        var updatedInventoryEquipments = await repository.QueryableAsNoTracking()
       .Include(x => x.Equipment).ThenInclude(x => x.Files).ThenInclude(x => x.UploadFile)
       .Include(x => x.InventoryDepartment).ThenInclude(x => x.Staffs).ThenInclude(y => y.Staff)
       .Include(x => x.Statuses)
       .Where(x => inventoryEquipmentIds.Contains(x.Id)).ToListAsync();

        updatedInventoryEquipments.ForEach(x =>
        {
            var staffId = models.FirstOrDefault()?.StaffId;
            if (staffId.HasValue)
            {
                x.InventoryDepartment.Staffs = x.InventoryDepartment.Staffs.Where(s => s.StaffId == staffId).ToList();
                x.Statuses = x.Statuses.Where(s => s.StaffId == staffId).ToList();
            }
        });
        return mapper.Map<List<InventoryEquipmentViewModel>>(updatedInventoryEquipments);
    }


}