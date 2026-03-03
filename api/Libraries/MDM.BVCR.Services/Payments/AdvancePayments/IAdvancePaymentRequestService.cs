using MDM.BVCR.Domain.PostViewModels.Payments.AdvancePayments;
using MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments;

namespace MDM.BVCR.Services.Payments.AdvancePayments
{
    public interface IAdvancePaymentRequestService
    {
        public Task<IQueryable<AdvancePaymentRequestViewModel>> GetAll();
        public Task<AdvancePaymentRequestViewModel> Add(PostAdvancePaymentRequestViewModel model);
        public Task<AdvancePaymentRequestViewModel> Update(Guid id, PostAdvancePaymentRequestViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
