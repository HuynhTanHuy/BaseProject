using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;

namespace MDM.BVCR.Services.Contracts
{
    public interface IContractService
    {
        public Task<IQueryable<ContractViewModel>> GetAll();
        public Task<ContractbyIdViewModel?> GetById(Guid id);
        public Task<ContractViewModel> Add(PostContractViewModel model);
        public Task<ContractViewModel> Update(Guid id, PutContractViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
