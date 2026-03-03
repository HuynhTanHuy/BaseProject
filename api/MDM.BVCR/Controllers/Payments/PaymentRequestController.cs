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
    [Route("odata/PaymentRequests")]
    [ApiController]
    [Authorize]
    public class PaymentRequestController(IPaymentRequestService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<PaymentRequestViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] List<PostPaymentRequestViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Add(models);
                if (resultObject != null)
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstPaymentRequests", "createMultiple", resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PaymentRequests")]
        public async Task<IActionResult> Put([FromBody] List<PostPaymentRequestViewModel> models)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Update(models);
                if (resultObject.Any())
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstPaymentRequests", "updateMultiple", resultObject);

                    return Ok(models);
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }

        }

        [HttpDelete]
        [Route("/odata/PaymentRequests/Multiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] List<Guid> ids)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                if (ids == null || !ids.Any())
                    return BadRequest("Danh sách Id không hợp lệ");

                var deleteIds = await service.Delete(ids);
                if (deleteIds.Any())
                {
                    await dataUpdateService.BroadcastDataChangedAsync("lstPaymentRequests", "deleteMultiple", new { Ids = deleteIds });

                    return Ok(deleteIds);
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
