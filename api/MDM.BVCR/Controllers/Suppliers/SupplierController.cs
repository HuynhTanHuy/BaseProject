using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Hospitals.Positions;
using MDM.BVCR.Services.Suppliers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Suppliers
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Suppliers")]
    [ApiController]
    [Authorize]
    public class SupplierController(ISupplierService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<SupplierViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostSupplierViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstSuppliers", "create", resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/Suppliers({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostSupplierViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstSuppliers", "update", new { Id = id, Model = model });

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
        [Route("/odata/Suppliers({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstSuppliers", "delete", new { Id = id });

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
