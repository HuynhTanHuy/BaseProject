using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.InventoryDepartments
{
    public interface IInventoryDepartmentService
    {
        public Task<IQueryable<InventoryDepartmentViewModel>> GetAll();
        public Task<List<InventoryDepartmentViewModel>> Add(List<PostInventoryDepartmentViewModel> models);
    }
}
