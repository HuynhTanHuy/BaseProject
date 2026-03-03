using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Services.Patients.ServiceGroups;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Patients
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/ServiceGroups")]
    [ApiController]
    [Authorize]
    public class ServiceGroupController(IServiceGroupService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<ServiceGroupViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
