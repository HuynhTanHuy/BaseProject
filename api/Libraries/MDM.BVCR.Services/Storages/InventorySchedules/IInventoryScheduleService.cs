using MDM.BVCR.Core.Models.Storages;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;

namespace MDM.BVCR.Services.Storages.InventorySchedules
{
    public interface IInventoryScheduleService
    {
        public Task<IQueryable<InventoryScheduleViewModel>> GetAll();
        public Task<InventorySchedule> Add(PostInventoryScheduleViewModel model);
        public Task<bool> Update(Guid id, PostInventoryScheduleViewModel model);
        public Task<bool> Approve(Guid id, ApproveInventoryScheduleViewModel model);
        public Task<bool> InProgress(Guid id);
        public Task<bool> Notice(Guid id, DateTime date);
        public Task<bool> Delete(Guid id);
    }
}
