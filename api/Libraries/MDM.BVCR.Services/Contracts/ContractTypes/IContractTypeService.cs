using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;

namespace MDM.BVCR.Services.Contracts.ContractTypes
{
    public interface IContractTypeService
    {
        public Task<IQueryable<ContractTypeViewModel>> GetAll();
        public Task<ContractType> Add(PostContractTypeViewModel model);
        public Task<bool> Update(Guid id, PostContractTypeViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
