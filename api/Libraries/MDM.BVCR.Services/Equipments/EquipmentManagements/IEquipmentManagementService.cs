using MDM.BVCR.Core.Models.Equipments;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;

namespace MDM.BVCR.Services.Equipments.EquipmentManagements
{
    public interface IEquipmentManagementService
    {
        public Task<IQueryable<EquipmentManagementViewModel>> GetAll();
        public Task<EquipmentManagement> Add(PostEquipmentManagementViewModel model);
    }
}
