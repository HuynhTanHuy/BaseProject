using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Lifecycles;
using MDM.BVCR.Domain.ViewModels.Lifecycles;
using MDM.BVCR.Services.Lifecycles;
using MDM.BVCR.Services.Lifecycles.RepairRequests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Lifecycles
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("odata/RepairRequests")]
    [ApiController]
    [Authorize]
    public class RepairRequestController(ILifecycleService lifecycleService, 
        IRepairRequestService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        public async Task<IQueryable<RepairRequestViewModel>> Get()
        {
            return await service.GetAll();
        }
        [HttpGet]
        [EnableQuery]
        [Route("/odata/RepairRequests({id:guid})/GetGeneral")]
        public async Task<IActionResult> GetLifecycles([FromRoute] Guid id)
        {
            var data = await lifecycleService.GetRepair(id);
            return Ok(new { message = "Successful", value = data });
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromBody]PostRepairRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Add( model);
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
        [Route("/odata/RepairRequests({id:guid})")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PostRepairRequestViewModel model)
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

        [HttpPut]
        [Route("/odata/RepairRequests({id:guid})/Receive")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] ReceiveRepairRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Receive(id, model);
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

        [HttpPut]
        [Route("/odata/RepairRequests({id:guid})/Assign")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] AssignRepairRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Assign(id, model);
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

        [HttpPut]
        [Route("/odata/RepairRequests({id:guid})/Survey")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] SurveyRepairRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.Survey(id, model);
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

        [HttpPut]
        [Route("/odata/RepairRequests({id:guid})/ApproveReview")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] ApproveReviewRepairRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.ApproveReview(id, model);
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

        [HttpPut]
        [Route("/odata/RepairRequests({id:guid})/AppointExternalUnit")]
        public async Task<IActionResult> Put(
            [FromRoute] Guid id,
            [FromBody] RepairRequestViewModel model)
        {
            if (!model.ExternalUnitAppointmentDate.HasValue)
                return BadRequest("ExternalUnitAppointmentDate is required");

            var resultObject = await service.AppointExternalUnit(
                id,
                model.ExternalUnitAppointmentDate.Value);

            return Ok(new { message = "Update successful", data = resultObject });
        }



        [HttpDelete]
        [Route("/odata/RepairRequests({id:guid})")]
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
