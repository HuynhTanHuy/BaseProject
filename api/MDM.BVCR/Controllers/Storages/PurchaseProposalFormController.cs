using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Storages;
using MDM.BVCR.Domain.ViewModels.Storages;
using MDM.BVCR.Services.Storages.PurchaseProposalForms;
using MDM.BVCR.Utility.Enums.Storages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Storages
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/PurchaseProposalForms")]
    [ApiController]
    [Authorize]
    public class PurchaseProposalFormController(IPurchaseProposalFormService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<PurchaseProposalFormViewModel>> Get()
        {
            return await service.GetAll();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostPurchaseProposalFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Add(model);

                return Created("Success", resultObject);
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostPurchaseProposalFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Update(id, model);
                if (checkUpdated)
                    return Ok(model);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})/TTBYTApprove()")]
        public async Task<IActionResult> TTBYTApprove([FromRoute] Guid id, [FromBody] UpdatePurchaseProposalFormStatusViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.TTBYTApprove(id, model);
                if (checkUpdated)
                    return Ok(model);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})/HospitalLeaderApprove()")]
        public async Task<IActionResult> HospitalLeaderApprove([FromRoute] Guid id, [FromBody] UpdatePurchaseProposalFormStatusViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.HospitalLeaderApprove(id, model);
                if (checkUpdated)
                    return Ok(model);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})/Assign()")]
        public async Task<IActionResult> Assign([FromRoute] Guid id, Guid staffId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.Assign(id, staffId);
                if (checkUpdated)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})/TTKTApproveDocument()")]
        public async Task<IActionResult> TTKTApproveDocument([FromRoute] Guid id, [FromBody] UpdatePurchaseProposalFormStatusViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.TTKTApproveDocument(id, model);
                if (checkUpdated)
                    return Ok(model);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})/TTBYTLeaderApproveDocument()")]
        public async Task<IActionResult> TTBYTLeaderApproveDocument([FromRoute] Guid id, [FromBody] UpdatePurchaseProposalFormStatusViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.TTBYTLeaderApproveDocument(id, model);
                if (checkUpdated)
                    return Ok(model);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})/HospitalLeaderApproveDocument()")]
        public async Task<IActionResult> HospitalLeaderApproveDocument([FromRoute] Guid id, [FromBody] UpdatePurchaseProposalFormStatusViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.HospitalLeaderApproveDocument(id, model);
                if (checkUpdated)
                    return Ok(model);
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpPut]
        [Route("/odata/PurchaseProposalForms({id:guid})/UpdateBiddingContractStatus()")]
        public async Task<IActionResult> UpdateBiddingContractStatus([FromRoute] Guid id, PurchaseProposalFormStatus status)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var checkUpdated = await service.UpdateBiddingContractStatus(id, status);
                if (checkUpdated)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }

        [HttpDelete]
        [Route("/odata/PurchaseProposalForms({id})")]
        public async Task<IActionResult> DELETE([FromRoute] Guid id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                bool checkDeleted = await service.Delete(id);
                if (checkDeleted)
                    return Ok();
                return NotFound();
            }
            catch (Exception ex)
            {
                return ErrosResponse(ex.Message);
            }
        }
    }
}
