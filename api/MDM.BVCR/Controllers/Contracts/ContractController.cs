using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Contracts;
using MDM.BVCR.Domain.ViewModels.Contracts;
using MDM.BVCR.Services.Contracts;
using MDM.BVCR.Services.DataUpdate;
using MDM.BVCR.Services.Hospitals.Positions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Contracts
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/Contracts")]
    [ApiController]
    [Authorize]
    public class ContractController(IContractService service, IDataUpdateService dataUpdateService) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<ContractViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpGet]
        [EnableQuery]
        [Route("/odata/Contracts/GetById({id:guid})")]
        public async Task<ContractbyIdViewModel?> GetById(Guid id)
        {
            return await service.GetById(id);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostContractViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstContracts", "create", resultObject);
                }

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/Contracts({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PutContractViewModel model)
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstContracts", "update", new { Id = id, Model = resultObject });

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
        [Route("/odata/Contracts({id:guid})")]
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
                    await dataUpdateService.BroadcastDataChangedAsync("lstContracts", "delete", new { Id = id });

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
