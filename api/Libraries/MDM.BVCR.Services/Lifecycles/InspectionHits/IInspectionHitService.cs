using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.InspectionHits
{
    public interface IInspectionHitService
    {
        public Task<IQueryable<InspectionHitViewModel>> GetAll();
        public Task<InspectionHit> Add(PostInspectionHitViewModel model);
        public Task<bool> Update(Guid id, PostInspectionHitViewModel model);
        public Task<bool> Complete(Guid id, CompleteInspectionHitViewModel model);
        public Task<bool> DepartmentConfirm(Guid id, DepartmentConfirmInspectionHitViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
