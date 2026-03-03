using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.MaterialGroups
{
    public interface IMaterialGroupService
    {
        public Task<IQueryable<MaterialGroupViewModel>> GetAll();
        public Task<MaterialGroup> Add(PostMaterialGroupViewModel model);
        public Task<bool> Update(Guid id, PostMaterialGroupViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
