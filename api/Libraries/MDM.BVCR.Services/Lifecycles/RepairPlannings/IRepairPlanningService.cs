using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.RepairPlannings
{
    public interface IRepairPlanningService
    {
        public Task<IQueryable<RepairPlanningViewModel>> GetAll();
        public Task<RepairPlanningViewModel> Add(PostRepairPlanningViewModel model);
        public Task<RepairPlanningViewModel> Approve(Guid id, ApproveRepairPlanningViewModel model);
        public Task<RepairPlanningViewModel> CreatedPurchaseProfile(Guid id);
        public Task<RepairPlanningViewModel> Delete(Guid id);
    }
}
