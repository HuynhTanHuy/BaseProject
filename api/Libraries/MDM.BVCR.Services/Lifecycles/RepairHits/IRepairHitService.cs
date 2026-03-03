using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.RepairHits
{
    public interface IRepairHitService
    {
        public Task<IQueryable<RepairHitViewModel>> GetAll();
        public Task<RepairHitViewModel> Add(PostRepairHitViewModel model);
        public Task<RepairHitViewModel> Update(Guid id, PostRepairHitViewModel model);
        public Task<RepairHitViewModel> Complete(Guid id, CompleteRepairHitViewModel model);
        public Task<RepairHitViewModel> DepartmentConfirm(Guid id, DepartmentConfirmRepairHitViewModel model);
        public Task<RepairHitViewModel> Delete(Guid id);
    }
}
