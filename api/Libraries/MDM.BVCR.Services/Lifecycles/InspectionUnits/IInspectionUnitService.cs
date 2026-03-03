using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.InspectionUnits
{
    public interface IInspectionUnitService
    {
        public Task<IQueryable<InspectionUnitViewModel>> GetAll();
        public Task<InspectionUnit> Add(PostInspectionUnitViewModel model);
        public Task<bool> Update(Guid id, PostInspectionUnitViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
