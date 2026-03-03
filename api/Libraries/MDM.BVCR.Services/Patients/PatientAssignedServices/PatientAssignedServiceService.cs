using AutoMapper;
using AutoMapper.QueryableExtensions;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Lifecycles;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Menus;
using MDM.BVCR.Domain.ViewModels.Patients;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Reflection;

namespace MDM.BVCR.Services.Patients.PatientAssignedServices
{
    public class PatientAssignedServiceService(
        IRepository<PatientAssignedService> repository,
    IMapper mapper)
        : IPatientAssignedServiceService
    {
        public async Task<IQueryable<PatientAssignedServiceViewModel>> GetAll()
        {
            var serviceGroups = await Task.Run(repository.QueryableAsNoTracking);

            return serviceGroups.ProjectTo<PatientAssignedServiceViewModel>(mapper.ConfigurationProvider);
        }
    }
}
