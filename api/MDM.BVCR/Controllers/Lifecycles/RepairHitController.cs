using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles.RepairHits;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/RepairHits")]
    [ApiController]
    [Authorize]
    public class RepairHitController(IRepairHitService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<RepairHitViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostRepairHitViewModel model)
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
                    return Ok(new { message = "Create successful", data = resultObject });
                }
                return NotFound(new { message = "No matching record found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/RepairHits({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostRepairHitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Update(id, model);
                if (resultObject != null)
                {
                    return Ok(new { message = "Update successful", data = resultObject });
                }
                return NotFound(new { message = "No matching record found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/RepairHits({id:guid})/Complete")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] CompleteRepairHitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Complete(id, model);
                if (resultObject != null)
                {
                    return Ok(new { message = "Update successful", data = resultObject });
                }
                return NotFound(new { message = "No matching record found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/RepairHits({id:guid})/DepartmentConfirm")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] DepartmentConfirmRepairHitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.DepartmentConfirm(id, model);
                if (resultObject != null)
                {
                    return Ok(new { message = "Update successful", data = resultObject });
                }
                return NotFound(new { message = "No matching record found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpDelete]
        [Route("/odata/RepairHits({id:guid})")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Delete(id);
                if (resultObject != null)
                {
                    return Ok(new { message = "Delete successful", data = resultObject });
                }
                return NotFound(new { message = "No matching record found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }
    }
}
