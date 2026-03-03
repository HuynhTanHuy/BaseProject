using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Domain.PostViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments;

namespace MDM.BVCR.Services.Payments
{
    public interface IPaymentRequestInvoiceService
    {
        public Task<IQueryable<PaymentRequestInvoiceViewModel>> GetAll();
        public Task<PaymentRequestInvoice> Add(PostPaymentRequestInvoiceViewModel model);
        public Task<bool> Update(Guid id, PostPaymentRequestInvoiceViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
