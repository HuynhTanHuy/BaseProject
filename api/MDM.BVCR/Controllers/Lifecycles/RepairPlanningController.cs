using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.RepairPlannings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/RepairPlannings")]
[ApiController]
[Authorize]
public class RepairPlanningController(IRepairPlanningService service) : OdataBaseController
{
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<RepairPlanningViewModel>> Get()
    {
        return await service.GetAll();
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostRepairPlanningViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.Add(model);
            if (resultObject != null)
            {
                return Ok(new { message = "Create successful", data = resultObject });
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpPut]
    [Route("/odata/RepairPlannings({id:guid})/Approve")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] ApproveRepairPlanningViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.Approve(id, model);
            if (resultObject != null)
            {
                return Ok(new { message = "Update successful", data = resultObject });
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpPut]
    [Route("/odata/RepairPlannings({id:guid})/CreatedPurchaseProfile")]
    public async Task<IActionResult> Put([FromRoute] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.CreatedPurchaseProfile(id);
            if (resultObject != null)
            {
                return Ok(new { message = "Update successful", data = resultObject });
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpDelete]
    [Route("/odata/RepairPlannings({id:guid})")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.Delete(id);
            if (resultObject != null)
            {
                return Ok(new { message = "Delete successful", data = resultObject });
            }
            return NotFound(new { message = "No matching record found." });
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
}