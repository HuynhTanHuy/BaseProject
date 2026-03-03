using MDM.BVCR.Core.Models.Hospitals;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Services.Hospitals.Departments
{
    public interface IDepartmentService
    {
        public Task<IQueryable<DepartmentViewModel>> GetAll();
        public Task<Department> Add(PostDepartmentViewModel model);
        public Task<bool> Delete(Guid id);
        public Task<bool> Update(Guid id, PostDepartmentViewModel model);
    }
}
