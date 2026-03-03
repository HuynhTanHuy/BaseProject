using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.PlanningMaterials;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/PlanningMaterials")]
[ApiController]
[Authorize]
public class PlanningMaterialController(IPlanningMaterialService service) : OdataBaseController
{
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<PlanningMaterialViewModel>> Get()
    {
        return await service.GetAll();
    }

    [HttpPut]
    [Route("/odata/PlanningMaterials/Settlement()")]
    public async Task<IActionResult> Put([FromRoute] Guid id, List<SettlementPlanningMaterialViewModel> models)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkUpdated = await service.Settlement(models);
            if (checkUpdated)
                return Ok();
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpDelete]
    [Route("/odata/PlanningMaterials({id:guid})")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkUpdated = await service.Delete(id);
            if (checkUpdated)
                return Ok();
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
}