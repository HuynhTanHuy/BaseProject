using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.PatientServiceEquipments
{
    public interface IPatientServiceEquipmentService
    {
        Task<IQueryable<PatientServiceEquipmentViewModel>> GetAll();
    }
}
