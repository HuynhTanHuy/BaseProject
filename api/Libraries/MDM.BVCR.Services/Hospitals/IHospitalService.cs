using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;

namespace MDM.BVCR.Services.Hospitals;

public interface IHospitalService
{
    public Task<IQueryable<HospitalViewModel>> GetAll();
    public Task<HospitalViewModel> GetById(Guid id);
    public Task<HospitalViewModel> Add(PostHospitalViewModel model);
    public Task<bool> Delete(Guid id);
    public Task<bool> Update(Guid id, PostHospitalViewModel model);
}