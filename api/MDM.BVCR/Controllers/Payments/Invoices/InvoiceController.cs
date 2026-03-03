using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Payments.Invoices;
using MDM.BVCR.Domain.ViewModels.Payments.Invoices;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Payments.Invoices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Payments.Invoices
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Invoices")]
    [ApiController]
    [Authorize]
    public class InvoiceController(IInvoiceService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<InvoiceViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostInvoiceViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstInvoices", "create", resultObject);
                    return Created("Success", new { message = "Create successful", data = resultObject });
                }
                return BadRequest(new { message = "Failed to create Invoice." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/Invoices({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostInvoiceViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstInvoices", "update", new { Id = id, Model = resultObject });
                    return Ok(new { message = "Update successful", data = resultObject });
                }
                return NotFound(new { message = "Invoice not found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }

        }

        [HttpDelete]
        [Route("/odata/Invoices({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstInvoices", "delete", new { Id = id });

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
