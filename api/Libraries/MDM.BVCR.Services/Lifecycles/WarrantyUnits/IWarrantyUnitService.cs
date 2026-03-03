using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.WarrantyUnits
{
    public interface IWarrantyUnitService
    {
        public Task<IQueryable<WarrantyUnitViewModel>> GetAll();
        public Task<WarrantyUnit> Add(PostWarrantyUnitViewModel model);
        public Task<bool> Update(Guid id, PostWarrantyUnitViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
