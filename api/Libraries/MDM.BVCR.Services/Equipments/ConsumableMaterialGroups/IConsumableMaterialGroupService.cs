using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.ConsumableMaterialGroups
{
    public interface IConsumableMaterialGroupService
    {
        public Task<IQueryable<ConsumableMaterialGroupViewModel>> GetAll();
        public Task<ConsumableMaterialGroup> Add(PostConsumableMaterialGroupViewModel model);
        public Task<bool> Update(Guid id, PostConsumableMaterialGroupViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
