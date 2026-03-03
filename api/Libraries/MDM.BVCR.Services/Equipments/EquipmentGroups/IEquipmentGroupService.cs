using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.EquipmentGroups
{
    public interface IEquipmentGroupService
    {
        public Task<IQueryable<EquipmentGroupViewModel>> GetAll();
        public Task<EquipmentGroup> Add(PostEquipmentGroupViewModel model);
        public Task<bool> Update(Guid id, PostEquipmentGroupViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
