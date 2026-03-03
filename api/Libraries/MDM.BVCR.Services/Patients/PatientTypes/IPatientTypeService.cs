using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.PatientTypes
{
    public interface IPatientTypeService
    {
        Task<IQueryable<PatientTypeViewModel>> GetAll();
    }
}
