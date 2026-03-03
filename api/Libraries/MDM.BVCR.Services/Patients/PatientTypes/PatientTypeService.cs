using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.PatientTypes
{
    public class PatientTypeService(
        IRepository<PatientType> repository,
        IMapper mapper)
        : IPatientTypeService
    {
        public async Task<IQueryable<PatientTypeViewModel>> GetAll()
        {
            var serviceGroups = await Task.Run(repository.QueryableAsNoTracking);

            return serviceGroups.ProjectTo<PatientTypeViewModel>(mapper.ConfigurationProvider);
        }
    }
}
