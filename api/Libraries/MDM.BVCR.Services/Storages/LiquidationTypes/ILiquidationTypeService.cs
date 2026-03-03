using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.LiquidationTypes
{
    public interface ILiquidationTypeService
    {
        public Task<IQueryable<LiquidationTypeViewModel>> GetAll();
        public Task<LiquidationType> Add(PostLiquidationTypeViewModel model);
        public Task<bool> Update(Guid id, PostLiquidationTypeViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
