using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.ServiceTypes
{
    public interface IServiceTypeService
    {
        Task<IQueryable<ServiceTypeViewModel>> GetAll();
    }
}
