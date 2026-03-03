using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts;

namespace MDM.BVCR.Services.Contracts.LiquidationContracts
{
    public interface ILiquidationContractDetailService
    {
        public Task<IQueryable<LiquidationContractDetailViewModel>> GetAll();
        public Task<LiquidationContractDetail> Add(PostLiquidationContractDetailViewModel model);
        public Task<bool> Update(Guid id, PostLiquidationContractDetailViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
