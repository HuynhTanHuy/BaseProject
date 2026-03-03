using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.PatientServiceEquipments
{
    public class PatientServiceEquipmentService(
        IRepository<PatientServiceEquipment> repository,
        IMapper mapper)
        : IPatientServiceEquipmentService
    {
        public async Task<IQueryable<PatientServiceEquipmentViewModel>> GetAll()
        {
            var serviceGroups = await Task.Run(repository.QueryableAsNoTracking);

            return serviceGroups.ProjectTo<PatientServiceEquipmentViewModel>(mapper.ConfigurationProvider);
        }
    }
}
