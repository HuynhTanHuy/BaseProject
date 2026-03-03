using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNoteEquipments
{
    public interface IGoodsDeliveryNoteEquipmentService
    {
        public Task<IQueryable<GoodsDeliveryNoteEquipmentViewModel>> GetAll();
    }
}
