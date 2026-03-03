using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Domain.ViewModels.Contracts.LiquidationContracts;
using MDM.BVCR.Services.Contracts.LiquidationContracts;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Hospitals.Positions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Contracts.LiquidationContracts
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/LiquidationContractDetails")]
    [ApiController]
    [Authorize]
    public class LiquidationContractDetailController(ILiquidationContractDetailService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<LiquidationContractDetailViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostLiquidationContractDetailViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstLiquidationContractDetails", "create", resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/LiquidationContractDetails({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostLiquidationContractDetailViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstLiquidationContractDetails", "update", new { Id = id, Model = model });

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
        [Route("/odata/LiquidationContractDetails({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstLiquidationContractDetails", "delete", new { Id = id });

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
