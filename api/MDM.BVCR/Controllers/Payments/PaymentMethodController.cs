using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Payments;
using MDM.BVCR.Domain.ViewModels.Payments;
using MDM.BVCR.Services.Payments;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Hospitals.Positions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Payments
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/PaymentMethods")]
    [ApiController]
    [Authorize]
    public class PaymentMethodController(IPaymentMethodService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<PaymentMethodViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostPaymentMethodViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstPaymentMethods", "create", resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PaymentMethods({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostPaymentMethodViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstPaymentMethods", "update", new { Id = id, Model = model });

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
        [Route("/odata/PaymentMethods({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstPaymentMethods", "delete", new { Id = id });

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
