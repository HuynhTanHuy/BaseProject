using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.MaintenanceUnits
{
    public interface IMaintenanceUnitService
    {
        public Task<IQueryable<MaintenanceUnitViewModel>> GetAll();
        public Task<MaintenanceUnit> Add(PostMaintenanceUnitViewModel model);
        public Task<bool> Update(Guid id, PostMaintenanceUnitViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
