using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using Microsoft.AspNetCore.Http;

namespace MDM.BVCR.Services.Storages.Liquidations
{
    public interface ILiquidationService
    {
        Task<IQueryable<LiquidationViewModel>> GetAll();
        Task<Liquidation> Add(PostLiquidationViewModel model);
        Task<bool> AddFiles(Guid id, PostLiquidationFileViewModel model);
        Task<bool> Update(Guid id, PostLiquidationViewModel model);
        Task<bool> UpdateStatus(Guid id, UpdateStatusLiquidationViewModel model);
        Task<bool> Liquidate(Guid id, List<PostLiquidationEquipmentViewModel> models);
        Task<bool> HandOver(Guid id);
        Task<bool> Delete(Guid id);
    }
}
