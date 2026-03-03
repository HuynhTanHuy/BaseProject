using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.RepairUnits
{
    public interface IRepairUnitService
    {
        public Task<IQueryable<RepairUnitViewModel>> GetAll();
        public Task<IQueryable<RepairUnitInfoViewModel>> GetByEquipmentId(Guid id);
        public Task<RepairUnitViewModel> Add(PostRepairUnitViewModel model);
        public Task<RepairUnitViewModel> Update(Guid id, PostRepairUnitViewModel model);
        public Task<RepairUnitViewModel> Delete(Guid id);
    }
}
