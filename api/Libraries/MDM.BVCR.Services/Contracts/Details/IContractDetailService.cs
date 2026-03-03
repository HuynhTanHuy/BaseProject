using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;

namespace MDM.BVCR.Services.Contracts.Detail
{
    public interface IContractDetailService
    {
        public Task<IQueryable<ContractDetailViewModel>> GetAll();
        public Task<ContractDetail> Add(PostContractDetailViewModel model);
        public Task<bool> Update(Guid id, PostContractDetailViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
