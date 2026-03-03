using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Suppliers;
using MDM.BVCR.Domain.ViewModels.Suppliers;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Suppliers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Suppliers
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/SupplierBankAccounts")]
    [ApiController]
    [Authorize]
    public class SupplierBankAccountController
        : OdataBaseController
    {
        private readonly ISupplierBankAccountService _service;
        private readonly IDataUpdateService _dataUpdateService;

        public SupplierBankAccountController(
            ISupplierBankAccountService service,
            IDataUpdateService dataUpdateService)
        {
            _service = service;
            _dataUpdateService = dataUpdateService;
        }

     
        [HttpGet]
        [EnableQuery]
        public IQueryable<SupplierBankAccountViewModel> Get()
        {
            return _service.GetAll();
        }

      
        [HttpPost]
        public async Task<IActionResult> Post(
            [FromBody] PostSupplierBankAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultObject = await _service.Add(model);
                if (resultObject != null)
                {
                    await _dataUpdateService.BroadcastDataChangedAsync( "lstSupplierBankAccounts","create",resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

       
        [HttpPut]
        [Route("/odata/SupplierBankAccounts({id:guid})")]
        public async Task<IActionResult> Put(
            [FromRoute] Guid id,
            [FromBody] PostSupplierBankAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultObject = await _service.Update(id, model);
                if (resultObject != null)
                {
                    await _dataUpdateService.BroadcastDataChangedAsync("lstSupplierBankAccounts", "update", new { Id = id, Model = resultObject });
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
        [Route("/odata/SupplierBankAccounts({id:guid})")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var checkDeleted = await _service.Delete(id);
                if (checkDeleted)
                {
                    await _dataUpdateService.BroadcastDataChangedAsync("lstSupplierBankAccounts","delete",new { Id = id });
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
