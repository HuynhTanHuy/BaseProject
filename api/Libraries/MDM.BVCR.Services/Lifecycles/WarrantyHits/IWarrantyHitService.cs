using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.WarrantyHits
{
    public interface IWarrantyHitService
    {
        public Task<IQueryable<WarrantyHitViewModel>> GetAll();
        public Task<WarrantyHit> Add(PostWarrantyHitViewModel model);
        public Task<bool> Update(Guid id, PostWarrantyHitViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
