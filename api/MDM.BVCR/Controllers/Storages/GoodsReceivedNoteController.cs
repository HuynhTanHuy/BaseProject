using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Storages.GoodsReceivedNotes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsReceivedNotes")]
    [ApiController]
    [Authorize]
    public class GoodsReceivedNoteController(IGoodsReceivedNoteService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsReceivedNoteViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostGoodsReceivedNoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var (resultObject, updatedEquipments) = await service.Add(model);

                if (resultObject != null)
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstGoodsReceivedNotes", "create", resultObject);
                    if (updatedEquipments.Any())
                    {
                        await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "update", updatedEquipments);
                    }
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/GoodsReceivedNotes({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostGoodsReceivedNoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var (checkUpdated, updatedEquipments) = await service.Update(id, model);
                if (checkUpdated)
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstGoodsReceivedNotes", "update", new { Id = id, Model = model });
                    if (updatedEquipments != null && updatedEquipments.Any())
                    {
                        await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "update", updatedEquipments);
                    }
                    return Ok(model);
                }    
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/GoodsReceivedNotes({id:guid})/Approve()")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] ApproveGoodsReceivedNoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Approve(id, model);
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
        [Route("/odata/GoodsReceivedNotes({id:guid})/Handover()")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] HandoverGoodsReceivedNoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                bool checkUpdated = await service.Handover(id, model);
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
        [Route("/odata/GoodsReceivedNotes({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstGoodsReceivedNotes", "delete", new { Id = id });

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
