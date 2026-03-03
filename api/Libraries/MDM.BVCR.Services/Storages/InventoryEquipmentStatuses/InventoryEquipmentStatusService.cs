using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Services.Storages.InventoryEquipmentStatuses;

public class InventoryEquipmentStatusService(
    IMapper mapper,
    IRepository<InventoryEquipmentStatus> repository)
    : IInventoryEquipmentStatusService
{
    public async Task<IQueryable<InventoryEquipmentStatusViewModel>> GetAll(Guid equipmentId)
    {
        var queryable = await Task.Run(() => repository.QueryableAsNoTracking()
            .Include(x => x.InventoryEquipment.InventoryDepartment.InventorySchedule)
            .Where(x => x.InventoryEquipment.EquipmentId == equipmentId)
        );
        
        return queryable.ProjectTo<InventoryEquipmentStatusViewModel>(mapper.ConfigurationProvider);
    }
}