using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.EquipmentTypes
{
    public interface IEquipmentTypeService
    {
        public Task<IQueryable<EquipmentTypeViewModel>> GetAll();
        public Task<EquipmentType> Add(PostEquipmentTypeViewModel model);
        public Task<bool> Update(Guid id, PostEquipmentTypeViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
