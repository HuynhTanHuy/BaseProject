using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;

namespace MDM.BVCR.Services.Contracts.ContractFundings
{
    public interface IContractFundingService
    {
        public Task<IQueryable<ContractFundingViewModel>> GetAll();
        public Task<ContractFunding> Add(PostContractFundingViewModel model);
        public Task<bool> Update(Guid id, PostContractFundingViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
