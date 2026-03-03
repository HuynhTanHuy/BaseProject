using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.ServiceGroups
{
    public class ServiceGroupService(
        IRepository<ServiceGroup> repository,
        IMapper mapper)
        : IServiceGroupService
    {
        public async Task<IQueryable<ServiceGroupViewModel>> GetAll()
        {
            var serviceGroups = await Task.Run(repository.QueryableAsNoTracking);

            return serviceGroups.ProjectTo<ServiceGroupViewModel>(mapper.ConfigurationProvider);
        }
    }
}
