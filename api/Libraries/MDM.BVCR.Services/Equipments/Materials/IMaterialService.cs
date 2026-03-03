using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.Materials
{
    public interface IMaterialService
    {
        public Task<IQueryable<MaterialViewModel>> GetAll();
        public Task<Material> Add(PostMaterialViewModel model);
        public Task<bool> Update(Guid id, PostMaterialViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
