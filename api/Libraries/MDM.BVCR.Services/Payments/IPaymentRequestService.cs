using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Domain.PostViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments;

namespace MDM.BVCR.Services.Payments
{
    public interface IPaymentRequestService
    {
        public Task<IQueryable<PaymentRequestViewModel>> GetAll();
        public Task<List<PaymentRequestViewModel>> Add(List<PostPaymentRequestViewModel> models);
        public Task<List<PaymentRequestViewModel>> Update(List<PostPaymentRequestViewModel> models);
        public Task<List<Guid>> Delete(List<Guid> idsRequest);
    }
}
