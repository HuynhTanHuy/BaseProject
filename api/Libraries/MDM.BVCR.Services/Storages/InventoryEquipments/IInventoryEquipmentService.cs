using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.InventoryEquipments
{
    public interface IInventoryEquipmentService
    {
        Task<IQueryable<InventoryEquipmentViewModel>> GetAll();
        Task<List<InventoryEquipmentViewModel>> Check(List<PostInventoryEquipmentStatusViewModel> models);
    }
}
