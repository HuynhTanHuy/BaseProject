using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles;
using MDM.BVCR.Services.Lifecycles.RepairUnits;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/RepairUnits")]
    [ApiController]
    [Authorize]
    public class RepairUnitController(IRepairUnitService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<RepairUnitViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpGet]
        [EnableQuery]
        [Route("/odata/RepairUnits({id:guid})/GetByEquipmentId")]
        public async Task<IActionResult> GetByEquipmentId([FromRoute] Guid id)
        {
            var data = await service.GetByEquipmentId(id);
            return Ok(new { message = "Successful", value = data });
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostRepairUnitViewModel model)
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
        [Route("/odata/RepairUnits({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostRepairUnitViewModel model)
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

        [HttpDelete]
        [Route("/odata/RepairUnits({id:guid})")]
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
