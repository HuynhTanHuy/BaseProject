using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Migrations;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Storages.GoodsDeliveryNotes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/GoodsDeliveryNotes")]
    [ApiController]
    [Authorize]
    public class GoodsDeliveryNoteController(IGoodsDeliveryNoteService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<GoodsDeliveryNoteViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostGoodsDeliveryNoteViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstGoodsDeliveryNotes", "create", resultObject);
                    if (updatedEquipments.Any())
                    {
                        await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "update", updatedEquipments);
                    }
                }

                return Created("Success", new { resultObject, updatedEquipments });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/GoodsDeliveryNotes({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostGoodsDeliveryNoteViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstGoodsDeliveryNotes", "update", new { Id = id, Model = model });

                    if (updatedEquipments != null && updatedEquipments.Any())
                    {
                        await dataUpdateService.BroadcastDataChangedAsync("lstEquipments", "update", updatedEquipments);
                    }

                    return Ok(new { model, updatedEquipments });
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/GoodsDeliveryNotes({id:guid})/Approve()")]
        public async Task<IActionResult> Approve([FromRoute] Guid id, [FromBody] ApproveGoodsDeliveryNoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Approve(id, model);
                if (checkUpdated)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/GoodsDeliveryNotes({id:guid})/Handover()")]
        public async Task<IActionResult> Handover([FromRoute] Guid id, [FromBody] HandoverGoodsDeliveryNoteViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Handover(id, model);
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
        [Route("/odata/GoodsDeliveryNotes({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstGoodsDeliveryNotes", "delete", new { Id = id });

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
