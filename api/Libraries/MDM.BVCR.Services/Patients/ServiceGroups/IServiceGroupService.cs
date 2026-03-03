using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.ServiceGroups
{
    public interface IServiceGroupService
    {
        Task<IQueryable<ServiceGroupViewModel>> GetAll();
    }
}
