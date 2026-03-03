using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Equipments.FundingSources;
using MDM.BVCR.Services.Hospitals.Positions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Equipments
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/FundingSources")]
    [ApiController]
    [Authorize]
    public class FundingSourceController(IFundingSourceService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<FundingSourceViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostFundingSourceViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstFundingSources", "create", resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/FundingSources({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostFundingSourceViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstFundingSources", "update", new { Id = id, Model = model });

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
        [Route("/odata/FundingSources({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstFundingSources", "delete", new { Id = id });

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
