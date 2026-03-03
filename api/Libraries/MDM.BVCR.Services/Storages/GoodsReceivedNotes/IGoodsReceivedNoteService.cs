using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNotes
{
    public interface IGoodsReceivedNoteService
    {
        public Task<IQueryable<GoodsReceivedNoteViewModel>> GetAll();
        public Task<(GoodsReceivedNote note, List<EquipmentViewModel> updatedEquipments)> Add(PostGoodsReceivedNoteViewModel model);
        public Task<(bool success, List<EquipmentViewModel> updatedEquipments)> Update(Guid id, PostGoodsReceivedNoteViewModel model);
        public Task<bool> Approve(Guid id, ApproveGoodsReceivedNoteViewModel model);
        public Task<bool> Handover(Guid id, HandoverGoodsReceivedNoteViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
