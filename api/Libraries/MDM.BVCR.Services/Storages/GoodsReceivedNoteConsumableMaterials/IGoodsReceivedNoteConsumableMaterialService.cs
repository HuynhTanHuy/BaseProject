using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.GoodsReceivedNoteConsumableMaterials
{
    public interface IGoodsReceivedNoteConsumableMaterialService
    {
        public Task<IQueryable<GoodsReceivedNoteConsumableMaterialViewModel>> GetAll();
    }
}
