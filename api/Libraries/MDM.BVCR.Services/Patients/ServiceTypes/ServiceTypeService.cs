using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.ServiceTypes
{
    public class ServiceTypeService(
        IRepository<ServiceType> repository,
        IMapper mapper)
        : IServiceTypeService
    {
        public async Task<IQueryable<ServiceTypeViewModel>> GetAll()
        {
            var serviceTypes = await Task.Run(repository.QueryableAsNoTracking);

            return serviceTypes.ProjectTo<ServiceTypeViewModel>(mapper.ConfigurationProvider);
        }
    }
}
