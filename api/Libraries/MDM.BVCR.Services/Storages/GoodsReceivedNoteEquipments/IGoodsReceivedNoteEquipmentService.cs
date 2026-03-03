using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteEquipments
{
    public interface IGoodsReceivedNoteEquipmentService
    {
        public Task<IQueryable<GoodsReceivedNoteEquipmentViewModel>> GetAll();
    }
}
