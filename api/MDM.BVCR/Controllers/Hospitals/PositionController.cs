using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Hospitals;
using MDM.BVCR.Domain.ViewModels.Hospitals;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Hospitals.Positions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Hospitals
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Positions")]
    [ApiController]
    [Authorize]
    public class PositionController(IPositionService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<PositionViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostPositionViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstPositions", "create", resultObject);
                }
                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/Positions({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostPositionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Update(id, model);
                if (checkUpdated)
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstPositions", "update", new { Id = id, Model = model });

                    return Ok(model);
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpDelete]
        [Route("/odata/Positions({id:guid})")]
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
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstPositions", "delete", new { Id = id });

                    return Ok();
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }
    }
}
