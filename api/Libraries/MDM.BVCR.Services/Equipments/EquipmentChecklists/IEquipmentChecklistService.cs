using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.EquipmentChecklists
{
    public interface IEquipmentChecklistService
    {
        public Task<IQueryable<EquipmentChecklistViewModel>> GetAll();
        public Task<EquipmentChecklist> Add(PostEquipmentChecklistViewModel model);
        public Task<bool> Update(Guid id, PostEquipmentChecklistViewModel model);
        public Task<bool> Delete(Guid id);
        public Task<bool> DeleteMultiple(Guid id);
        public Task<List<EquipmentChecklist>> AddMultiple(Guid equipmentId, List<PostEquipmentChecklistViewModel> models);
        public Task<bool> UpdateMultiple(Guid equipmentId, List<PostEquipmentChecklistViewModel> models);
    }
}
