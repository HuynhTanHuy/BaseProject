using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;

namespace MDM.BVCR.Services.Patients.ResultTemplates
{
    public class ResultTemplateService(
        IRepository<ResultTemplate> repository,
        IMapper mapper)
        : IResultTemplateService
    {
        public async Task<IQueryable<ResultTemplateViewModel>> GetAll()
        {
            var serviceGroups = await Task.Run(repository.QueryableAsNoTracking);

            return serviceGroups.ProjectTo<ResultTemplateViewModel>(mapper.ConfigurationProvider);
        }
    }
}
