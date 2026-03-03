using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;

namespace MDM.BVCR.Services.Lifecycles.EquipmentMovings
{
    public interface IEquipmentMovingService
    {
        Task<IQueryable<EquipmentMovingViewModel>> GetAll();
        Task<EquipmentMovingViewModel> Add(PostEquipmentMovingViewModel model);
        Task<EquipmentMovingViewModel> Receive(Guid id, ReceiveEquipmentViewModel model);
        Task<EquipmentMovingViewModel> DepartmentConfirm(Guid id, DepartmentConfirmEquipmentMovingViewModel model);
    }
}
