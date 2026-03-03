using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Services.Patients.PatientAssignedServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Patients
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/PatientAssignedServices")]
    [ApiController]
    [Authorize]
    public class PatientAssignedServiceController(IPatientAssignedServiceService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<PatientAssignedServiceViewModel>> GetAll()
        {
            return await service.GetAll();
        }
    }
}
