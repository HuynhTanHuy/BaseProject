using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Equipments;
using MDM.BVCR.Domain.ViewModels.Equipments;
using MDM.BVCR.Services.Equipments.EquipmentChecklists;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MDM.BVCR.Controllers.Equipments
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/EquipmentChecklists")]
    [ApiController]
    [Authorize]
    public class EquipmentChecklistController(IEquipmentChecklistService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<EquipmentChecklistViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostEquipmentChecklistViewModel model)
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
        [Route("/odata/EquipmentChecklists({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostEquipmentChecklistViewModel model)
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

        [HttpDelete]
        [Route("/odata/EquipmentChecklists({id:guid})")]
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
        [HttpDelete]
        [Route("/odata/EquipmentChecklists({id:guid})/Multiple")]
        public async Task<IActionResult> DeleteMultiple([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var checkDeleted = await service.DeleteMultiple(id);
                if (checkDeleted)
                    return Ok(new { Message = "Deleted successfully" });
                return NotFound(new { Message = "No checklist found to delete" });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPost]
        [Route("/odata/EquipmentChecklists({id:guid})/Multiple")]
        public async Task<IActionResult> AddMultiple([FromRoute] Guid id, [FromBody] List<PostEquipmentChecklistViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.AddMultiple(id, models);

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/EquipmentChecklists({id:guid})/Multiple")]
        public async Task<IActionResult> UpdateMultiple([FromRoute] Guid id, [FromBody] List<PostEquipmentChecklistViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.UpdateMultiple(id, models);
                if (checkUpdated)
                    return Ok(models);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }
    }
}
