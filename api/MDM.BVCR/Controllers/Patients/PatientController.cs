using MDM.BVCR.AuthorizeProviders;
using MDM.BVCR.Controllers.Base;
using MDM.BVCR.Domain.PostViewModels.Patients;
using MDM.BVCR.Domain.ViewModels.Patients;
using MDM.BVCR.Services.Patients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace MDM.BVCR.Controllers.Patients
{
    [ApiExplorerSettings(IgnoreApi = false)]
    [ApiController]
    [Authorize]
    public class PatientController(IPatientService service) : OdataBaseController
    {
        [HttpGet]
        [EnableQuery]
        [Route("odata/Patients")]
        public async Task<IQueryable<PatientViewModel>> Get()
        {
            return await service.GetAll();
        }
        [HttpGet]
        [EnableQuery]
        [Route("odata/Patients/GetServices")]
        public async Task<IActionResult> GetServices(DateTime ExecutionTime, string PatientCode)
        {
            var data = await service.GetServices(ExecutionTime, PatientCode);
            return Ok(new { message = "Successful", value = data });
        }
        [HttpPost]
        [Route("odata/Patients")]
        public async Task<IActionResult> Post([FromBody] PostPatientViewModel model)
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
        [HttpPost]
        [Route("odata/Patients/AddServices")]
        public async Task<IActionResult> AddServices([FromBody] PostPatientServiceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var resultObject = await service.AddServices(model);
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
    }
}
