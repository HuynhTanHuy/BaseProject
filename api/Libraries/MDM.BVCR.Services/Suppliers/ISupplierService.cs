using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers;

namespace MDM.BVCR.Services.Suppliers
{
    public interface ISupplierService
    {
        public Task<IQueryable<SupplierViewModel>> GetAll();
        public Task<Supplier> Add(PostSupplierViewModel model);
        public Task<bool> Update(Guid id, PostSupplierViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
