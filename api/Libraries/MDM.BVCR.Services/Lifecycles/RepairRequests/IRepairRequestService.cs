using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using Microsoft.AspNetCore.Http;

namespace MDM.BVCR.Services.Lifecycles.RepairRequests
{
    public interface IRepairRequestService
    {
        public Task<IQueryable<RepairRequestViewModel>> GetAll();
        public Task<RepairRequestViewModel> Add(PostRepairRequestViewModel model);
        public Task<RepairRequestViewModel> Update(Guid id, PostRepairRequestViewModel model);
        public Task<RepairRequestViewModel> Receive(Guid id, ReceiveRepairRequestViewModel model);
        public Task<RepairRequestViewModel> Assign(Guid id, AssignRepairRequestViewModel model);
        public Task<RepairRequestViewModel> Survey(Guid id, SurveyRepairRequestViewModel model);
        public Task<RepairRequestViewModel> ApproveReview(Guid id, ApproveReviewRepairRequestViewModel model);
        public Task<RepairRequestViewModel> AppointExternalUnit(Guid id, DateTime date);
        public Task<RepairRequestViewModel> Delete(Guid id);
    }
}
