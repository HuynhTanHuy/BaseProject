using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.MaintenanceHits;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace MDM.BVCR.Controllers.Lifecycles
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/MaintenanceHits")]
    [ApiController]
    [Authorize]
    public class MaintenanceHitController(IMaintenanceHitService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<MaintenanceHitViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostMaintenanceHitViewModel model)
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
        [Route("/odata/MaintenanceHits({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostMaintenanceHitViewModel model)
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
        [Route("/odata/MaintenanceHits({id:guid})/Complete()")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] CompleteMaintenanceHitViewModel model)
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
        [Route("/odata/MaintenanceHits({id:guid})/DepartmentConfirm()")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] DepartmentConfirmMaintenanceHitViewModel model)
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

        [HttpPut]
        [Route("/odata/MaintenanceHits({id:guid})/Check()")]
        public async Task<IActionResult> Check([FromRoute] Guid id, [FromBody] List<PostMaintenanceHitChecklistViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var result = await service.Check(id, models);

                return Ok(new
                {
                    message = "Success",
                    value = result
                });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpDelete]
        [Route("/odata/MaintenanceHits({id:guid})")]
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
}
