using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;
using MDM.BVCR.Services.Contracts.PartnerTypes;
using MDM.BVCR.Services.DataUpdate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Contracts
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/PartnerTypes")]
    [ApiController]
    [Authorize]
    public class PartnerTypeController(IPartnerTypeService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<PartnerTypeViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostPartnerTypeViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstPartnerTypes", "create", resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PartnerTypes({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostPartnerTypeViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstPartnerTypes", "update", new { Id = id, Model = model });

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
        [Route("/odata/PartnerTypes({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstPartnerTypes", "delete", new { Id = id });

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
