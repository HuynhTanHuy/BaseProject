using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Utility.Enums.Storages;

namespace MDM.BVCR.Services.Storages.PurchaseProposalForms
{
    public interface IPurchaseProposalFormService
    {
        public Task<IQueryable<PurchaseProposalFormViewModel>> GetAll();
        public Task<PurchaseProposalForm> Add(PostPurchaseProposalFormViewModel model);
        public Task<bool> Update(Guid id, PostPurchaseProposalFormViewModel model);
        public Task<bool> TTBYTApprove(Guid id, UpdatePurchaseProposalFormStatusViewModel model);
        public Task<bool> HospitalLeaderApprove(Guid id, UpdatePurchaseProposalFormStatusViewModel model);
        public Task<bool> Assign(Guid id, Guid staffId);
        public Task<bool> TTKTApproveDocument(Guid id, UpdatePurchaseProposalFormStatusViewModel model);
        public Task<bool> TTBYTLeaderApproveDocument(Guid id, UpdatePurchaseProposalFormStatusViewModel model);
        public Task<bool> HospitalLeaderApproveDocument(Guid id, UpdatePurchaseProposalFormStatusViewModel model);
        public Task<bool> UpdateBiddingContractStatus(Guid id, PurchaseProposalFormStatus status);
        public Task<bool> Delete(Guid id);
    }
}
