using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteMaterials
{
    public interface IGoodsReceivedNoteMaterialService
    {
        public Task<IQueryable<GoodsReceivedNoteMaterialViewModel>> GetAll();
    }
}
