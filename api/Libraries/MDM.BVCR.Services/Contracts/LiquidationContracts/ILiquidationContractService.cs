using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts;

namespace MDM.BVCR.Services.Contracts.LiquidationContracts
{
    public interface ILiquidationContractService
    {
        IQueryable<LiquidationContractViewModel> GetAll();
        public Task<LiquidationContract> Add(PostLiquidationContractViewModel model);
        public Task<bool> Update(Guid id, PostLiquidationContractViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
