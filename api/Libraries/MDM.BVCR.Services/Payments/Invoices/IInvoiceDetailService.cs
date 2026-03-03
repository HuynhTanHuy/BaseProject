using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Domain.PostViewModels.Payments.Invoices;
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;

namespace MDM.BVCR.Services.Payments.Invoices
{
    public interface IInvoiceDetailService
    {
        public Task<IQueryable<InvoiceDetailViewModel>> GetAll();
        public Task<InvoiceDetail> Add(PostInvoiceDetailViewModel model);
        public Task<bool> Update(Guid id, PostInvoiceDetailViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
