using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Models.Patients;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.MaintenanceHitChecklists;
using MDM.BVCR.Services.Lifecycles.MaintenanceHits;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/MaintenanceHitChecklists")]
    [ApiController]
    [Authorize]
    public class MaintenanceHitChecklistController(IMaintenanceHitChecklistService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        [Route("/odata/MaintenanceHitChecklists/GetByMaintenanceHitId({id:guid})")]
        public async Task<IActionResult> GetByMaintenanceHitId([FromRoute] Guid id)
        {
            var query = await service.GetByMaintenanceHitId(id);
            return Ok(new { message = "Successful", value = query });
        }
    }
}
