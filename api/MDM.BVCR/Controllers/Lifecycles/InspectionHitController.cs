using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.InspectionHits;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles;

[ApiExplorerSettings(IgnoreApi = false)]
[Route("odata/InspectionHits")]
[ApiController]
[Authorize]
public class InspectionHitController(IInspectionHitService service) : OdataBaseController
{
    [HttpGet]
    [EnableQuery]
    public async Task<IQueryable<InspectionHitViewModel>> Get()
    {
        return await service.GetAll();
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PostInspectionHitViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var resultObject = await service.Add(model);

            return Created("Success", resultObject);
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpPut]
    [Route("/odata/InspectionHits({id:guid})")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostInspectionHitViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkUpdated = await service.Update(id, model);
            if (checkUpdated)
                return Ok(model);
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpPut]
    [Route("/odata/InspectionHits({id:guid})/Complete()")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] CompleteInspectionHitViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkUpdated = await service.Complete(id, model);
            if (checkUpdated)
                return Ok(model);
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpPut]
    [Route("/odata/InspectionHits({id:guid})/DepartmentConfirm()")]
    public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] DepartmentConfirmInspectionHitViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkUpdated = await service.DepartmentConfirm(id, model);
            if (checkUpdated)
                return Ok(model);
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }

    [HttpDelete]
    [Route("/odata/InspectionHits({id:guid})")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        try
        {
            var checkDeleted = await service.Delete(id);
            if (checkDeleted)
                return Ok();
            return NotFound();
        }
        catch (Exception ex)
        {
            return ErrosResponse(ex.Message);
        }
    }
}