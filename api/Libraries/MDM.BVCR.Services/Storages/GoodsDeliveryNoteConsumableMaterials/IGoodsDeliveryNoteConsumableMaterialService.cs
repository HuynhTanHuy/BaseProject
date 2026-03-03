using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNoteConsumableMaterials
{
    public interface IGoodsDeliveryNoteConsumableMaterialService
    {
        public Task<IQueryable<GoodsDeliveryNoteConsumableMaterialViewModel>> GetAll();
    }
}
