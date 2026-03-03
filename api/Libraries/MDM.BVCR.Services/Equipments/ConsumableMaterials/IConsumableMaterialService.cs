using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.ConsumableMaterials
{
    public interface IConsumableMaterialService
    {
        public Task<IQueryable<ConsumableMaterialViewModel>> GetAll();
        public Task<ConsumableMaterial> Add(PostConsumableMaterialViewModel model);
        public Task<bool> Update(Guid id, PostConsumableMaterialViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
