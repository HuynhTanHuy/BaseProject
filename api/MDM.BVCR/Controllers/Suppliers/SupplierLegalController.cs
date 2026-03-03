using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Core.Interfaces;
using MDM.BVCR.Core.Models.Suppliers;
using MDM.BVCR.Domain.PostViewModels.Suppliers.SupplierLegals;
using MDM.BVCR.Domain.ViewModels.Suppliers.SupplierLegals;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Suppliers;
using MDM.BVCR.Services.Suppliers.SupplierLegals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;

namespace MDM.BVCR.Controllers.Suppliers
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/SupplierLegals")]
    [ApiController]
    [Authorize]
    public class SupplierLegalController(
        ISupplierLegalService service,
        IRepository<Supplier> supplierRepository,
        IDataUpdateService dataUpdateService
    ) : OdataBaseController
    {

        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<SupplierLegalViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostSupplierLegalViewModel model)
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
                    var modelForSignalR = new
                    {
                        resultObject.Id,
                        resultObject.Code,
                        resultObject.TaxCode,
                        resultObject.SupplierName,
                        resultObject.CreateDate
                    };

                    await dataUpdateService.BroadcastDataChangedAsync( "lstSupplierLegals", "createExpand", new
                    {
                        Id = resultObject.Id,
                        Model = modelForSignalR,
                        Expands = new Dictionary<string, object>
                        {
                            ["lstSuppliers"] = resultObject.Suppliers,
                        }
                    });
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }


        [HttpPut]
        [Route("/odata/SupplierLegals({id:guid})")]
        public async Task<IActionResult> Put(
            [FromRoute] Guid id,
            [FromBody] PostSupplierLegalViewModel model
        )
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
                    var modelForSignalR = new
                    {
                        resultObject.Id,
                        resultObject.Code,
                        resultObject.TaxCode,
                        resultObject.SupplierName,
                        resultObject.CreateDate
                    };
                    await dataUpdateService.BroadcastDataChangedAsync("lstSupplierLegals", "updateExpand", new
                    {
                        Id = resultObject.Id,
                        Model = modelForSignalR,
                        Expands = new Dictionary<string, object>
                        {
                            ["lstSuppliers"] = resultObject.Suppliers,
                        }
                    });
                }

                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }


        [HttpDelete]
        [Route("/odata/SupplierLegals({id:guid})")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var suppliers = await supplierRepository.QueryableAsNoTracking()
            .Where(x => !x.Delete && x.SupplierLegalId == id)
            .Select(x => new { x.Id }).ToListAsync();

                var checkDeleted = await service.Delete(id);
                if (checkDeleted)
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstSupplierLegals", "deleteExpand", new
                    {
                        Id = id,
                        Expands = new Dictionary<string, object>
                        {
                            ["lstSuppliers"] = suppliers
                        }
                    });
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