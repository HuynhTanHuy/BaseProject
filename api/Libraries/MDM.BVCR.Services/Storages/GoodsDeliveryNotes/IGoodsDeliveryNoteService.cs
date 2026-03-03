using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNotes
{
    public interface IGoodsDeliveryNoteService
    {
        public Task<IQueryable<GoodsDeliveryNoteViewModel>> GetAll();
        public Task<(GoodsDeliveryNote note, List<EquipmentViewModel> updatedEquipments)> Add(PostGoodsDeliveryNoteViewModel model);
        public Task<(bool success, List<EquipmentViewModel> updatedEquipments)> Update(Guid id, PostGoodsDeliveryNoteViewModel model);
        public Task<bool> Approve(Guid id, ApproveGoodsDeliveryNoteViewModel model);
        public Task<bool> Handover(Guid id, HandoverGoodsDeliveryNoteViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
