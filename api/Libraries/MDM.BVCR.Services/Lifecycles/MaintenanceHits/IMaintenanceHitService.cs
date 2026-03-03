using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.MaintenanceHits
{
    public interface IMaintenanceHitService
    {
        public Task<IQueryable<MaintenanceHitViewModel>> GetAll();
        public Task<MaintenanceHit> Add(PostMaintenanceHitViewModel model);
        public Task<bool> Update(Guid id, PostMaintenanceHitViewModel model);
        public Task<bool> Complete(Guid id, CompleteMaintenanceHitViewModel model);
        public Task<bool> DepartmentConfirm(Guid id, DepartmentConfirmMaintenanceHitViewModel model);
        public Task<List<MaintenanceHitChecklistViewModel>> Check(Guid id, List<PostMaintenanceHitChecklistViewModel> models);
        public Task<bool> Delete(Guid id);
    }
}
