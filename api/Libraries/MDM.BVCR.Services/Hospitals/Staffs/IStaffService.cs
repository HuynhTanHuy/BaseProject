using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Services.Hospitals.Staffs
{
    public interface IStaffService
    {
        public Task<IQueryable<StaffViewModel>> GetAll();
        public Task<StaffViewModel> GetStaffByUserId(Guid taiKhoanId);
        public Task<Staff> Add(PostStaffViewModel model);
        public Task<bool> Update(Guid id, PostStaffViewModel model);
        public Task<StaffViewModel> UpdateInfo(Guid id, UpdateStaffInfoViewModel model);
        public Task<bool> Delete(Guid id);

        public Task<bool> LinkUser(Guid staffId, Guid userId);
    }
}
