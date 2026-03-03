using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.PostViewModels.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients
{
    public interface IPatientService
    {
        Task<IQueryable<PatientViewModel>> GetAll();
        Task<Patient> Add(PostPatientViewModel model);
        Task<IQueryable<PatientAssignedViewModel>> GetServices(DateTime ExecutionTime, string PatientCode);
        Task<IQueryable<PatientAssignedViewModel>> AddServices(PostPatientServiceViewModel model);
    }
}
