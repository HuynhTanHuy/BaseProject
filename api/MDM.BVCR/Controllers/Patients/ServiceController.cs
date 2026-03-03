using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Services.Patients.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Patients
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Services")]
    [ApiController]
    [Authorize]
    public class ServiceController(IServiceService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<ServiceViewModel>> Get()
        {
            return await service.GetAll();
        }
    }
}
