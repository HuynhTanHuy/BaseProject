using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.Services
{
    public class ServiceService(
        IRepository<Service> repository,
        IMapper mapper) : IServiceService
    {
        public async Task<IQueryable<ServiceViewModel>> GetAll()
        {
            var services = await Task.Run(repository.QueryableAsNoTracking);

            return services.ProjectTo<ServiceViewModel>(mapper.ConfigurationProvider);
        }
    }
}
