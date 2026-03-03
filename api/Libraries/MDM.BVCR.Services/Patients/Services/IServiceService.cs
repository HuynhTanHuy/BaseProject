using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.Services
{
    public interface IServiceService
    {
        Task<IQueryable<ServiceViewModel>> GetAll();
    }
}
