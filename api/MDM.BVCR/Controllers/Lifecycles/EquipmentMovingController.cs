using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.EquipmentMovings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/EquipmentMovings")]
[ApiController]
[Authorize]
public class EquipmentMovingController(IEquipmentMovingService service) : OdataBaseController
{
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<EquipmentMovingViewModel>> Get()
    {
        return await service.GetAll();
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostEquipmentMovingViewModel model)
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
    [Route("/odata/EquipmentMovings({id:guid})/Receive")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] ReceiveEquipmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.Receive(id, model);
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
    [Route("/odata/EquipmentMovings({id:guid})/DepartmentConfirm")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] DepartmentConfirmEquipmentMovingViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.DepartmentConfirm(id, model);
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
}