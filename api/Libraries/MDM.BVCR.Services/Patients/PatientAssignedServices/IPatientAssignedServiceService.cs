using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.PatientAssignedServices
{
    public interface IPatientAssignedServiceService
    {
        Task<IQueryable<PatientAssignedServiceViewModel>> GetAll();
    }
}
