using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Payments.AdvancePayments;
using MDM.BVCR.Domain.ViewModels.Payments.AdvancePayments;
using MDM.BVCR.Services.Payments;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Hospitals.Positions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using MDM.BVCR.Services.Payments.AdvancePayments;

namespace MDM.BVCR.Controllers.Payments.AdvancePayments
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/AdvancePaymentRequests")]
    [ApiController]
    [Authorize]
    public class AdvancePaymentRequestController(IAdvancePaymentRequestService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<AdvancePaymentRequestViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostAdvancePaymentRequestViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstAdvancePaymentRequests", "create", resultObject);
                    return Created("Success", new { message = "Create successful", data = resultObject });
                }
                return BadRequest(new { message = "Failed to create AdvancePaymentRequest." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/AdvancePaymentRequests({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostAdvancePaymentRequestViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstAdvancePaymentRequests", "update", new { Id = id, Model = resultObject });
                    return Ok(new { message = "Update successful", data = resultObject });
                }
                return NotFound(new { message = "AdvancePaymentRequest not found." });
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }

        }

        [HttpDelete]
        [Route("/odata/AdvancePaymentRequests({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstAdvancePaymentRequests", "delete", new { Id = id });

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
