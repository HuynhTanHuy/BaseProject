using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Files;
using MDM.BVCR.Domain.ViewModels.Files;
using MDM.BVCR.Services.Files;
using Microsoft.AspNetCore.Mvc;

namespace MDM.BVCR.Controllers.Files
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/UploadFiles")]
    [ApiController]
    [Authorize]
    public class UploadFileController(
        IUploadFileService service,
        IWebHostEnvironment env)
        : OdataBaseController
    {
        [HttpGet]
        [Route("/odata/Equipments({id:guid})/UploadFiles")]
        public async Task<IQueryable<UploadFileViewModel>> GetForEquipment([FromRoute] Guid id)
        {
            return await service.GetAllForEquipment(id);
        }

        [HttpGet]
        [Route("/odata/RepairRequests({id:guid})/UploadFiles")]
        public async Task<IQueryable<UploadFileViewModel>> GetForRepairRequest([FromRoute] Guid id)
        {
            return await service.GetAllForRepairRequest(id);
        }

        [HttpGet]
        [Route("/odata/Liquidations({id:guid})/UploadFiles")]
        public async Task<IQueryable<UploadFileViewModel>> GetForLiquidation([FromRoute] Guid id)
        {
            return await service.GetAllForLiquidation(id);
        }

        [HttpGet]
        [Route("/odata/UploadFiles({id:guid})")]
        public async Task<IActionResult> Get([FromRoute] Guid id)
        {
            var file = await service.Get(id);
            var path = Path.Combine(env.WebRootPath, file.Path, file.Name);

            if (System.IO.File.Exists(path))
            {
                return File(System.IO.File.OpenRead(path), "application/octet-stream", Path.GetFileName(path));
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Post(PostUploadFileViewModel model)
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
        [HttpPost]
        [Route("AddMultiple")]
        public async Task<IActionResult> AddMultiple(PostUploadFilesViewModel model, Guid equipmentId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.AddMultiple(model, equipmentId);

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/UploadFiles({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostUploadFileViewModel model)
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
        [Route("/odata/UploadFiles({id:guid})")]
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
        [Route("/odata/UploadFiles/Multiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] List<Guid> ids)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkDeleted = await service.DeleteMultiple(ids);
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
}
