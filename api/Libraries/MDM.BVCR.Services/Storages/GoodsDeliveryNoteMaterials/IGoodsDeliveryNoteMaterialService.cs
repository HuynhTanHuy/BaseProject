using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsDeliveryNoteMaterials
{
    public interface IGoodsDeliveryNoteMaterialService
    {
        public Task<IQueryable<GoodsDeliveryNoteMaterialViewModel>> GetAll();
    }
}
