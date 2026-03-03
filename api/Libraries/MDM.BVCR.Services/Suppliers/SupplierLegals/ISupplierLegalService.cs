using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers.SupplierLegals;
using MDM.BVCR.Domain.ViewModels.Suppliers.SupplierLegals;

namespace MDM.BVCR.Services.Suppliers.SupplierLegals
{
    public interface ISupplierLegalService
    {
        Task<IQueryable<SupplierLegalViewModel>> GetAll();
        Task<SupplierLegalResultViewModel> Add(PostSupplierLegalViewModel model);
        Task<SupplierLegalResultViewModel> Update(Guid id, PostSupplierLegalViewModel model);
        Task<bool> Delete(Guid id);
    }
}
