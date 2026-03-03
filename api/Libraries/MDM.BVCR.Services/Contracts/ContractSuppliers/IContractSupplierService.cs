using MDM.BVCR.Core.Models.Contract;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;

namespace MDM.BVCR.Services.Contracts.ContractSuppliers
{
    public interface IContractSupplierService
    {
        public Task<IQueryable<ContractSupplierViewModel>> GetAll();
        public Task<ContractSupplier> Add(PostContractSupplierViewModel model);
        public Task<bool> Update(Guid id, PostContractSupplierViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
