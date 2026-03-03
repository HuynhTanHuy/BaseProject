using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.InventoryEquipmentStatuses;

public interface IInventoryEquipmentStatusService
{
    Task<IQueryable<InventoryEquipmentStatusViewModel>> GetAll(Guid equipmentId);
}