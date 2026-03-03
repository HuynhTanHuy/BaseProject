using MDM.BVCR.Core.Models.Payment;
using MDM.BVCR.Domain.PostViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments;

namespace MDM.BVCR.Services.Payments
{
    public interface IPaymentMethodService
    {
        public Task<IQueryable<PaymentMethodViewModel>> GetAll();
        public Task<PaymentMethod> Add(PostPaymentMethodViewModel model);
        public Task<bool> Update(Guid id, PostPaymentMethodViewModel model);
        public Task<bool> Delete(Guid id);
    }
}
