using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Services.Patients.ServiceTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Patients
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/ServiceTypes")]
    [ApiController]
    [Authorize]
    public class ServiceTypeController(IServiceTypeService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<ServiceTypeViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
